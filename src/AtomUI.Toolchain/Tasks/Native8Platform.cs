using AtomUI.Build.Tasks.Registration;

namespace AtomUI.Build.Tasks;

/// <summary>
/// Selects the native helpers from the SDK's host pack. The target determines the JIT ABI and executable format.
/// </summary>
internal readonly record struct Native8Platform(Native8Format Format, string Architecture)
{
    internal static Native8Platform FromRid(string rid) => rid switch
    {
        "linux-x64" or "linux-musl-x64" => new(Native8Format.Elf, "x64"),
        "linux-arm64" or "linux-musl-arm64" => new(Native8Format.Elf, "arm64"),
        "osx-x64" => new(Native8Format.MachO, "x64"),
        "osx-arm64" => new(Native8Format.MachO, "arm64"),
        "win-x64" => new(Native8Format.Pe, "x64"),
        "win-arm64" => new(Native8Format.Pe, "arm64"),
        _ => throw new InvalidDataException($"Unsupported Native8 runtime identifier '{rid}'.")
    };

    internal static string[] GetNativeHelpers(string hostRid, string targetRid)
    {
        var host = FromRid(hostRid);
        var target = FromRid(targetRid);
        if (host.Format != target.Format)
        {
            throw new InvalidDataException($"Native8 cannot cross-compile from {hostRid} to {targetRid}.");
        }

        var prefix = host.Format == Native8Format.Pe ? "" : "lib";
        var suffix = host.Format switch
        {
            Native8Format.Pe => ".dll",
            Native8Format.MachO => ".dylib",
            _ => ".so"
        };
        var jit = target.Architecture == "arm64" ? "universal_arm64" :
            target.Format == Native8Format.Pe ? "win_x64" : "unix_x64";
        string[] helpers =
        [
            $"{prefix}jitinterface_{host.Architecture}{suffix}",
            $"{prefix}objwriter{suffix}",
            $"{prefix}clrjit_{jit}_{host.Architecture}{suffix}"
        ];
        // The Linux object writer resolves its C++ runtime relative to its own location.
        return host.Format == Native8Format.Elf ? [.. helpers, "libc++.so.1", "libc++abi.so.1"] : helpers;
    }
}
