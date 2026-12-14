"""Publish the actual browser Gallery with a temporary entry point and verify its toolbar in Chromium."""
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from queue import Queue, Empty
import os
import shutil
import subprocess
import tempfile
from threading import Thread
import xml.etree.ElementTree as ET


ROOT = Path(__file__).resolve().parents[3]
HOST = "controlgallery/AtomUIGallery.Browser/AtomUIGallery.Browser.csproj"


def browser():
    for name in ("google-chrome", "chromium", "chromium-browser", "chrome",
                 "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
                 str(Path(os.environ.get("ProgramFiles", "")) / "Google/Chrome/Application/chrome.exe")):
        executable = shutil.which(name)
        if executable:
            return executable
    raise RuntimeError("Install Chrome or Chromium for browser Gallery verification")


def exercise(temp, server, reports):
    task = Thread(target=server.serve_forever, daemon=True)
    task.start()
    try:
        command = [browser(), "--headless", "--no-first-run", "--no-default-browser-check",
                   "--disable-background-networking", "--window-size=1280,900",
                   f"--user-data-dir={temp / 'profile'}", f"http://127.0.0.1:{server.server_port}/"]
        with subprocess.Popen(command) as process:
            try:
                try:
                    result = reports.get(timeout=150)
                except Empty:
                    raise RuntimeError("No result from the browser Gallery") from None
                if result != "PASS browser direction overlay RTL LTR FollowLanguage":
                    raise RuntimeError(result)
                print(result)
            finally:
                process.terminate()
                try:
                    process.wait(timeout=10)
                except subprocess.TimeoutExpired:
                    process.kill()
    finally:
        server.shutdown()
        task.join()


def publish(temp, port):
    # Only the verification build gets the entry point. Keep the normal intermediate files untouched.
    entry = temp / "BrowserEntry.cs"
    source = Path(__file__).with_name(entry.name).read_text()
    entry.write_text(source.replace("ENDPOINT", f"http://127.0.0.1:{port}/report"))
    project = ET.Element("Project")
    ET.SubElement(project, "Import", Project=str(ROOT / "Directory.Build.props"))
    condition = "'$(MSBuildProjectName)' == 'AtomUIGallery.Browser'"
    props = ET.SubElement(project, "PropertyGroup", Condition=condition)
    ET.SubElement(props, "OutputPath").text = str(temp / "bin") + "/"
    ET.SubElement(props, "IntermediateOutputPath").text = str(temp / "obj") + "/"
    ET.SubElement(props, "StartupObject").text = "AtomUIGallery.Browser.BrowserEntry"
    items = ET.SubElement(project, "ItemGroup", Condition=condition)
    ET.SubElement(items, "Compile", Include=str(entry), Link=entry.name)
    path = temp / "menu.props"
    ET.ElementTree(project).write(path, encoding="utf-8")
    subprocess.run(["dotnet", "publish", HOST, "-c", "Debug", "-m:1", "-nr:false", "-p:PublishTrimmed=false",
                    "-p:RunAOTCompilation=false", f"-p:DirectoryBuildPropsPath={path}", "-o", str(temp / "out")],
                   cwd=ROOT, check=True)


def verify(temp):
    reports = Queue()

    class Handler(SimpleHTTPRequestHandler):
        def log_message(self, *args):
            pass

        def do_POST(self):
            if self.path != "/report":
                self.send_error(404)
                return
            message = self.rfile.read(min(16384, int(self.headers["Content-Length"]))).decode()
            self.send_response(204)
            self.end_headers()
            reports.put(message)

    with ThreadingHTTPServer(("127.0.0.1", 0), partial(Handler, directory=str(temp / "out/wwwroot"))) as server:
        publish(temp, server.server_port)
        exercise(temp, server, reports)


if __name__ == "__main__":
    with tempfile.TemporaryDirectory(prefix="atomui-browser-gallery-") as folder:
        verify(Path(folder))
