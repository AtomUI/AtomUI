using System.Text.Json;
using AtomUI.Build.Tasks.Registration;
using Shouldly;
using Xunit;

namespace AtomUI.Build.Tasks.Tests;

public class Net8EngineToolchainTests
{
    [Theory]
    [InlineData("illink, Version=8.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "8.0.27+a6bde67c", true)]
    [InlineData("illink, Version=8.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "8.0.34+0123abcd", true)]
    [InlineData("illink, Version=8.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "8.0.35-servicing.26500.1+ab", true)]
    [InlineData("illink, Version=10.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "10.0.8", false)]
    [InlineData("illink, Version=7.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "7.0.20", false)]
    [InlineData("illink, Version=8.0.0.0, Culture=neutral, PublicKeyToken=0123456789abcdef", "8.0.34", false)]
    [InlineData("illink, Version=8.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "10.0.8", false)]
    public void Linker_identity_requires_official_engine_major_8(string identity, string version, bool accepted)
        => Net8EngineToolchain.IsSupportedLinker(identity, version).ShouldBe(accepted);

    [Fact]
    public void Tasks_and_engine_must_be_one_servicing_release()
    {
        Net8EngineToolchain.IsSameEngine("8.0.34+aaa", "8.0.34+bbb").ShouldBeTrue();
        Net8EngineToolchain.IsSameEngine("8.0.34+aaa", "8.0.33+aaa").ShouldBeFalse();
    }

    /// <summary>
    /// A servicing update may change the package version and casing, but loading helpers from a different
    /// host or engine major would mix incompatible native interfaces.
    /// </summary>
    [Theory]
    [InlineData("osx-arm64", "/p/runtime.osx-arm64.microsoft.dotnet.ilcompiler/8.0.27", true)]
    [InlineData("osx-arm64", "/dotnet/packs/runtime.osx-arm64.Microsoft.DotNet.ILCompiler/8.0.34", true)]
    [InlineData("linux-x64", "/p/runtime.linux-x64.microsoft.dotnet.ilcompiler/8.0.34", true)]
    [InlineData("linux-arm64", "/p/runtime.linux-arm64.microsoft.dotnet.ilcompiler/8.0.34", true)]
    [InlineData("linux-arm64", "/p/runtime.osx-arm64.microsoft.dotnet.ilcompiler/8.0.34", false)]
    [InlineData("linux-x64", "/p/runtime.linux-arm64.microsoft.dotnet.ilcompiler/8.0.34", false)]
    [InlineData("osx-arm64", "/p/runtime.osx-arm64.microsoft.dotnet.ilcompiler/10.0.15", false)]
    [InlineData("osx-arm64", "/p/runtime.osx-x64.microsoft.dotnet.ilcompiler/8.0.34", false)]
    [InlineData("osx-arm64", "/p/runtime.osx-arm64.microsoft.dotnet.ilcompiler/not-a-version", false)]
    public void Native_compiler_package_requires_official_ilc_major_8_for_the_host(string host, string directory, bool accepted)
        => Net8EngineToolchain.IsSupportedNativeCompilerPackage(directory, host).ShouldBe(accepted);

    /// <summary>
    /// A cross-architecture build loads the JIT into the host process while generating code for the target.
    /// Linux also needs the object writer’s versioned C++ libraries in the frozen tool directory.
    /// </summary>
    [Theory]
    [InlineData("linux-x64", "linux-arm64", "libclrjit_universal_arm64_x64.so")]
    [InlineData("linux-musl-arm64", "linux-musl-arm64", "libclrjit_universal_arm64_arm64.so")]
    [InlineData("win-x64", "win-x64", "clrjit_win_x64_x64.dll")]
    [InlineData("win-arm64", "win-x64", "clrjit_win_x64_arm64.dll")]
    [InlineData("osx-x64", "osx-x64", "libclrjit_unix_x64_x64.dylib")]
    [InlineData("osx-arm64", "osx-x64", "libclrjit_unix_x64_arm64.dylib")]
    public void Native_helpers_use_host_libraries_and_one_target_jit(string host, string target, string jit)
    {
        var files = Native8Platform.GetNativeHelpers(host, target);
        files.Single(file => file.Contains("clrjit")).ShouldBe(jit);
        if (host.StartsWith("linux-", StringComparison.Ordinal))
        {
            files.ShouldContain("libc++.so.1");
            files.ShouldContain("libc++abi.so.1");
        }
    }

    /// <summary>
    /// A matching CPU alone cannot make a foreign operating system or an unsupported target runnable.
    /// </summary>
    [Fact]
    public void Native_compiler_rejects_cross_os_and_unrecognized_pairs()
    {
        Should.Throw<InvalidDataException>(() => Native8Platform.GetNativeHelpers("linux-x64", "win-x64"));
        Should.Throw<InvalidDataException>(() => Native8Platform.GetNativeHelpers("osx-arm64", "linux-arm64"));
        Should.Throw<InvalidDataException>(() => Native8Platform.GetNativeHelpers("win-x64", "win-x86"));
    }

    /// <summary>
    /// The Windows loader needs room for native DLL names beneath the snapshot root. Changing a helper
    /// must still select a new snapshot, and tampering with the frozen copy must invalidate cache reuse.
    /// </summary>
    [Fact]
    public void Frozen_compiler_keeps_Windows_helper_paths_short_and_content_bound()
    {
        const string windowsRoot = @"D:\a\_temp\n8\net8.0-win-arm64-aot\Host\obj\Release\net8.0\win-arm64\AtomUIRegistration\native8\inputs";
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var tools = root.CreateSubdirectory("host").FullName;
            var inputs = Path.Combine(root.FullName, "inputs");
            var assembly = typeof(Net8EngineToolchainTests).Assembly;
            var compiler = Path.Combine(tools, "ilc.dll");
            var writer = Path.Combine(tools, "objwriter.dll");
            File.WriteAllText(compiler, "driver");
            var helpers = Native8Platform.GetNativeHelpers("win-arm64", "win-arm64");
            foreach (var name in helpers)
            {
                File.WriteAllText(Path.Combine(tools, name), name);
            }

            string Freeze() => ConditionalRegistrationSnapshot.PrepareInputs(inputs, [assembly.Location],
                assembly.FullName!, "Release", [new(compiler, "tool", tools)], compilerBundleRoot: tools);

            var manifest = Freeze();
            using var snapshot = JsonDocument.Parse(File.ReadAllText(manifest));
            var paths = snapshot.RootElement.GetProperty("additionalInputs").EnumerateArray()
                .Select(entry => entry.GetProperty("path").GetString()!).ToDictionary(path => Path.GetFileName(path));
            foreach (var name in helpers)
            {
                var relative = Path.GetRelativePath(inputs, paths[name]);
                Path.Combine(windowsRoot, relative).Length.ShouldBeLessThan(260);
                Path.GetDirectoryName(paths[name]).ShouldBe(Path.GetDirectoryName(paths["ilc.dll"]));
            }
            Freeze().ShouldBe(manifest);
            File.WriteAllText(paths["objwriter.dll"], "corrupt");
            Should.Throw<InvalidDataException>(() => Freeze());
            File.WriteAllText(writer, "second");
            Freeze().ShouldNotBe(manifest);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    /// <summary>
    /// A symbol outside the exported data set cannot identify the linked object, even when the name matches.
    /// </summary>
    [Fact]
    public void Compilation_receipt_must_be_exported_once_in_the_target_format()
    {
        const string symbol = "__atomui_compile_0123456789abcdef0123456789abcdef";
        string[] list = ["_" + symbol];
        string[] script = ["V1.0 {", "    global: _init; _fini;", "        " + symbol + ";", "    local: *;", "};"];
        Native8Exports.HasSingleReceipt(["EXPORTS", "   " + symbol + " DATA"], symbol, Native8Format.Pe).ShouldBeTrue();
        Native8Exports.HasSingleReceipt(["EXPORTS", symbol], symbol, Native8Format.Pe).ShouldBeFalse();
        Native8Exports.HasSingleReceipt(list, symbol, Native8Format.MachO).ShouldBeTrue();
        Native8Exports.HasSingleReceipt(script, symbol, Native8Format.Elf).ShouldBeTrue();
        Native8Exports.HasSingleReceipt(script, symbol, Native8Format.MachO).ShouldBeFalse();
        Native8Exports.HasSingleReceipt(list, symbol, Native8Format.Elf).ShouldBeFalse();
        Native8Exports.HasSingleReceipt([.. script[..3], .. script[2..]], symbol, Native8Format.Elf).ShouldBeFalse();
        Native8Exports.HasSingleReceipt([.. script[..2], "local:", .. script[2..]], symbol, Native8Format.Elf).ShouldBeFalse();
    }

    /// <summary>
    /// Both compilation and failure cleanup must run on machines with only a later runtime installed.
    /// </summary>
    [Fact]
    public void Native_compiler_launcher_rolls_forward_by_major()
    {
        var windows = PrepareNative8RegistrationTask.CreateWindowsLauncher(@"C:\Program Files\dotnet.exe", ["C:\\100%", "id"]);
        windows.ShouldContain("\"C:\\Program Files\\dotnet.exe\" exec --roll-forward Major \"%~dp0..\\host\\ilc.dll\" %*");
        windows.ShouldContain("--atomui-cleanup-invocation \"C:\\100%%\" \"id\"");
        windows.ShouldContain("exit /b %status%");
        var launcher = PrepareNative8RegistrationTask.CreateCompilerLauncher("/usr/local/share/dotnet/dotnet", ["/owned", "id"]);
        launcher.ShouldContain("'/usr/local/share/dotnet/dotnet' exec --roll-forward Major \"$base/host/ilc.dll\" \"$@\"");
        launcher.ShouldContain("'/usr/local/share/dotnet/dotnet' exec --roll-forward Major \"$base/host/ilc.dll\" --atomui-cleanup-invocation '/owned' 'id'");
    }

    [Fact]
    public void Prepared_host_rolls_forward_by_major()
    {
        using var config = JsonDocument.Parse(PrepareNet8LinkHostTask.HostConfig);
        config.RootElement.GetProperty("runtimeOptions").GetProperty("rollForward").GetString().ShouldBe("Major");
    }
}
