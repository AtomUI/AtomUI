using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.Definitions;
using Avalonia;
using Microsoft.Win32.SafeHandles;
using Shouldly;
using Xunit;

namespace AtomUI.Core.Tests.Theme;

[Collection(ThemeConfigProviderTestCollection.Name)]
public class UserDirectoryThemeDefinitionResolverTests
{
    [Fact]
    public void Default_Directory_Uses_Application_Data_Application_Id_And_Themes()
    {
        using var directory = new TemporaryDirectory();
        var resolver = new UserDirectoryThemeDefinitionResolver();

        var result = resolver.Resolve(new ThemeDefinitionResolveContext(
            "AtomUIGallery",
            directory.Path,
            false,
            0));

        result.Success.ShouldBeTrue();
        result.Sources.ShouldBeEmpty();
        Directory.Exists(System.IO.Path.Combine(
            directory.Path,
            "AtomUIGallery",
            "Themes")).ShouldBeTrue();
    }

    [Fact]
    public void Resolver_Uses_Only_Top_Level_Theme_Files_In_Ordinal_Path_Order()
    {
        using var directory = new TemporaryDirectory();
        Directory.CreateDirectory(System.IO.Path.Combine(directory.Path, "nested"));
        File.WriteAllText(System.IO.Path.Combine(directory.Path, "b.theme.xml"), ThemeXml("B"));
        File.WriteAllText(System.IO.Path.Combine(directory.Path, "a.theme.xml"), ThemeXml("A"));
        File.WriteAllText(System.IO.Path.Combine(directory.Path, "ignored.xml"), ThemeXml("Ignored"));
        File.WriteAllText(
            System.IO.Path.Combine(directory.Path, "nested", "nested.theme.xml"),
            ThemeXml("Nested"));
        var resolver = new UserDirectoryThemeDefinitionResolver(directory.Path);

        var result = resolver.Resolve(Context());

        result.Success.ShouldBeTrue();
        result.Sources.Select(static source => System.IO.Path.GetFileName(source.SourceIdentity))
              .ShouldBe(["a.theme.xml", "b.theme.xml"]);
    }

    [Fact]
    public void Resolver_Rejects_The_Whole_Directory_When_File_Or_Byte_Limits_Are_Exceeded()
    {
        using var directory = new TemporaryDirectory();
        File.WriteAllText(System.IO.Path.Combine(directory.Path, "a.theme.xml"), ThemeXml("A"));
        File.WriteAllText(System.IO.Path.Combine(directory.Path, "b.theme.xml"), ThemeXml("B"));

        var tooMany = new UserDirectoryThemeDefinitionResolver(
            directory.Path,
            maxFiles: 1,
            maxTotalBytes: 1024 * 1024).Resolve(Context());
        var tooLarge = new UserDirectoryThemeDefinitionResolver(
            directory.Path,
            maxFiles: 10,
            maxTotalBytes: 8).Resolve(Context());

        tooMany.Success.ShouldBeFalse();
        tooMany.Sources.ShouldBeEmpty();
        tooLarge.Success.ShouldBeFalse();
        tooLarge.Sources.ShouldBeEmpty();
    }

    [Fact]
    public void Resolver_Rejects_Symbolic_Link_Files()
    {
        using var directory = new TemporaryDirectory();
        var target = System.IO.Path.Combine(directory.Path, "target.xml");
        var link = System.IO.Path.Combine(directory.Path, "linked.theme.xml");
        File.WriteAllText(target, ThemeXml("Linked"));
        CreateTestLink(new FileInfo(link), target);

        var result = new UserDirectoryThemeDefinitionResolver(directory.Path).Resolve(Context());

        result.Success.ShouldBeFalse();
        result.Sources.ShouldBeEmpty();
        result.Diagnostics.ShouldContain(static diagnostic => diagnostic.Code == "ATMTHM4103");
    }

    [Fact]
    public void User_Theme_Stream_Open_Does_Not_Follow_A_Final_Symbolic_Link()
    {
        using var directory = new TemporaryDirectory();
        var target = System.IO.Path.Combine(directory.Path, "target.theme.xml");
        var link = System.IO.Path.Combine(directory.Path, "linked.theme.xml");
        File.WriteAllText(target, ThemeXml("Linked"));
        CreateTestLink(new FileInfo(link), target);

        var error = Should.Throw<IOException>(() => ThemeDefinitionFileStream.OpenReadNoFollow(link));
        if (OperatingSystem.IsWindows())
        {
            // Opening an unknown reparse tag normally also fails. Require the explicit handle check.
            error.InnerException.ShouldBeNull();
        }
    }

    [Fact]
    public void User_Theme_Stream_Open_Rejects_A_Named_Pipe()
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
        {
            return;
        }

        using var directory = new TemporaryDirectory();
        var pipe = System.IO.Path.Combine(directory.Path, "pipe.theme.xml");
        if (MkFifo(pipe, Convert.ToUInt32("600", 8)) != 0)
        {
            var error = Marshal.GetLastPInvokeError();
            throw new IOException(
                $"Could not create named pipe for theme source test: {new Win32Exception(error).Message}",
                new Win32Exception(error));
        }

        Should.Throw<IOException>(() => ThemeDefinitionFileStream.OpenReadNoFollow(pipe));
    }

    [Fact]
    public void Resolver_Freezes_A_Canonical_Root_When_An_Ancestor_Is_A_Symbolic_Link()
    {
        using var directory = new TemporaryDirectory();
        var realParent = System.IO.Path.Combine(directory.Path, "real");
        var realThemes = System.IO.Path.Combine(realParent, "themes");
        var linkedParent = System.IO.Path.Combine(directory.Path, "linked-parent");
        Directory.CreateDirectory(realThemes);
        File.WriteAllText(System.IO.Path.Combine(realThemes, "theme.theme.xml"), ThemeXml("Theme"));
        CreateTestLink(new DirectoryInfo(linkedParent), realParent);
        try
        {
            var result = new UserDirectoryThemeDefinitionResolver(
                System.IO.Path.Combine(linkedParent, "themes")).Resolve(Context());

            result.Success.ShouldBeTrue();
            result.Sources.ShouldHaveSingleItem().SourceIdentity
                  .ShouldStartWith(ThemeDefinitionFileStream.GetCanonicalDirectoryPath(realThemes));
            result.Sources[0].SourceIdentity.ShouldNotContain("linked-parent");
        }
        finally
        {
            // Recursive deletion can require mount management privileges for a Windows junction.
            Directory.Delete(linkedParent);
        }
    }

    [Fact]
    public void Invalid_User_Theme_Falls_Back_To_Static_Catalog_And_Exposes_Diagnostics()
    {
        HeadlessTestApp.Run(() =>
        {
            using var directory = new TemporaryDirectory();
            File.WriteAllText(System.IO.Path.Combine(directory.Path, "invalid.theme.xml"), "<Theme>");
            var builder = new ThemeManagerBuilder(Application.Current!.GetType()).AddAntDesign();
            builder.UseUserThemeDirectory(directory.Path);
            var manager = builder.Build();

            manager.InitializeApplication(Application.Current!);

            manager.Themes.Select(static theme => theme.Id).ShouldBe([
                "$AntDesign",
                AntDesignThemes.DaybreakBlue
            ]);
            manager.ThemeCatalogDiagnostics.ShouldContain(static diagnostic =>
                diagnostic.Severity == ThemeDiagnosticSeverity.Error);
        });
    }

    [Fact]
    public void Builder_Appends_Valid_User_Themes_After_Static_Themes()
    {
        HeadlessTestApp.Run(() =>
        {
            using var directory = new TemporaryDirectory();
            File.WriteAllText(System.IO.Path.Combine(directory.Path, "green.theme.xml"),
                ThemeXml("PolarGreen"));
            var builder = new ThemeManagerBuilder(Application.Current!.GetType()).AddAntDesign();
            builder.UseUserThemeDirectory(directory.Path);
            var manager = builder.Build();

            manager.InitializeApplication(Application.Current!);

            manager.Themes.Select(static theme => theme.Id).ShouldBe([
                "$AntDesign",
                AntDesignThemes.DaybreakBlue,
                "PolarGreen"
            ]);
        });
    }

    [Fact]
    public void A_V1_User_Theme_Is_Not_Read_And_Its_Diagnostic_Names_The_Conversion_Command()
    {
        // Review Focus 1: the application starts, the v1 file is unavailable, and the diagnostic says why and how to fix it.
        HeadlessTestApp.Run(() =>
        {
            using var directory = new TemporaryDirectory();
            File.WriteAllText(System.IO.Path.Combine(directory.Path, "legacy.theme.xml"), """
                <Theme xmlns="https://atomui.net/schemas/theme/v1" Id="Legacy" Name="Legacy" Appearance="Light">
                  <Algorithms><Algorithm Id="Default" /></Algorithms>
                </Theme>
                """);
            File.WriteAllText(System.IO.Path.Combine(directory.Path, "green.theme.xml"), ThemeXml("PolarGreen"));
            var builder = new ThemeManagerBuilder(Application.Current!.GetType()).AddAntDesign();
            builder.UseUserThemeDirectory(directory.Path);
            var manager = builder.Build();

            manager.InitializeApplication(Application.Current!);

            // An invalid file keeps the whole user directory out (the static catalog stays), as for any invalid theme.
            manager.Themes.Select(static theme => theme.Id).ShouldBe(["$AntDesign", AntDesignThemes.DaybreakBlue]);
            var diagnostic = manager.ThemeCatalogDiagnostics.ShouldHaveSingleItem();
            diagnostic.Code.ShouldBe("ATMTHM1004");
            diagnostic.Message.ShouldContain("v1");
            diagnostic.Message.ShouldContain("ConvertAtomUIThemeDefinitions");
        });
    }

    private static void CreateTestLink(FileSystemInfo link, string target)
    {
        const int privilegeNotHeld = unchecked((int)0x80070522);
        try
        {
            link.CreateAsSymbolicLink(target);
        }
        catch (IOException error) when (OperatingSystem.IsWindows() && error.HResult == privilegeNotHeld)
        {
            // Restricted Windows accounts can still exercise both reparse-point rejection and
            // canonicalization through an ancestor junction on the real file system.
            if (link is DirectoryInfo)
            {
                WindowsThemeReparsePoint.CreateJunction(link.FullName, target);
            }
            else
            {
                WindowsThemeReparsePoint.CreateFile(link.FullName);
            }
        }

        File.GetAttributes(link.FullName).HasFlag(FileAttributes.ReparsePoint).ShouldBeTrue();
    }

    private static ThemeDefinitionResolveContext Context()
    {
        return new ThemeDefinitionResolveContext("TestApp", string.Empty, false, 0);
    }

    private static string ThemeXml(string id)
    {
        return $$"""
                 <Theme xmlns="https://atomui.net/schemas/theme/v2"
                        Id="{{id}}"
                        Name="{{id}}"
                        Language="AntDesign"
                        Appearance="Light" />
                 """;
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        internal TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                $"atomui-theme-tests-{Guid.NewGuid():N}");
            Directory.CreateDirectory(Path);
        }

        internal string Path { get; }

        public void Dispose()
        {
            Directory.Delete(Path, recursive: true);
        }
    }

    [SupportedOSPlatform("windows")]
    private static class WindowsThemeReparsePoint
    {
        private const uint SetReparsePoint = 0x000900A4;
        private const uint MountPointTag = 0xA0000003;
        private const uint TestFileTag = 0x0000A701;

        internal static void CreateFile(string path)
        {
            // A private REPARSE_GUID_DATA_BUFFER needs no filter driver. The reader must reject
            // every reparse tag before it reads any data, including a tag it does not recognize.
            using var handle = File.OpenHandle(path, FileMode.CreateNew, FileAccess.Write);
            var buffer = new byte[24];
            BitConverter.TryWriteBytes(buffer, TestFileTag);
            new Guid("04a55bb3-24b2-4fd4-bf66-a23069ac66e7").TryWriteBytes(buffer.AsSpan(8));
            SetPoint(handle, buffer);
        }

        internal static void CreateJunction(string path, string target)
        {
            const uint genericWrite = 0x40000000;
            const uint backupSemantics = 0x02000000;
            const uint openReparsePoint = 0x00200000;
            Directory.CreateDirectory(path);
            using var handle = CreateFileW(path, genericWrite, FileShare.None, IntPtr.Zero, FileMode.Open,
                backupSemantics | openReparsePoint, IntPtr.Zero);
            if (handle.IsInvalid)
            {
                throw new Win32Exception(Marshal.GetLastPInvokeError());
            }

            // Mount point offsets are byte offsets into PathBuffer. Both UTF-16 names are
            // terminated, but the terminators are excluded from their individual lengths.
            var substitute = Encoding.Unicode.GetBytes(@"\??\" + target);
            var print = Encoding.Unicode.GetBytes(target);
            var buffer = new byte[16 + substitute.Length + 2 + print.Length + 2];
            BitConverter.TryWriteBytes(buffer, MountPointTag);
            BitConverter.TryWriteBytes(buffer.AsSpan(4), checked((ushort)(buffer.Length - 8)));
            BitConverter.TryWriteBytes(buffer.AsSpan(10), checked((ushort)substitute.Length));
            BitConverter.TryWriteBytes(buffer.AsSpan(12), checked((ushort)(substitute.Length + 2)));
            BitConverter.TryWriteBytes(buffer.AsSpan(14), checked((ushort)print.Length));
            substitute.CopyTo(buffer, 16);
            print.CopyTo(buffer, 16 + substitute.Length + 2);
            SetPoint(handle, buffer);
        }

        private static void SetPoint(SafeFileHandle handle, byte[] buffer)
        {
            if (!DeviceIoControl(handle, SetReparsePoint, buffer, buffer.Length, IntPtr.Zero, 0, out _, IntPtr.Zero))
            {
                throw new Win32Exception(Marshal.GetLastPInvokeError());
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFileW(
            string path, uint access, FileShare share, IntPtr security, FileMode mode, uint flags, IntPtr template);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DeviceIoControl(
            SafeFileHandle handle, uint code, byte[] input, int inputSize, IntPtr output, int outputSize,
            out uint bytesReturned, IntPtr overlapped);
    }

    [DllImport("libc", EntryPoint = "mkfifo", SetLastError = true)]
    private static extern int MkFifo(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string path,
        uint mode);
}
