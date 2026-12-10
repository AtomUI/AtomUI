using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using Microsoft.Build.Framework;

namespace AtomUI.Build.Tasks;

/// <summary>
/// Decides from content, never from file times, whether an intermediate assembly is the output of a completed Avalonia
/// XAML compilation, and records that fact in a stamp file.
/// </summary>
/// <remarks>
/// Avalonia's XAML compiler rewrites the assembly in place with Cecil and keeps the module version id that Csc
/// produced, so the identity alone cannot tell a compiled assembly from the raw Csc output of the same inputs. The
/// assembly is verified when it can be read, defines a type in the <c>CompiledAvaloniaXaml</c> namespace, which only
/// the XAML compiler emits, and has the module version id in the stamp. The stamp tells a completed compilation from
/// one that wrote the compiled types but stopped before the reference assembly and the symbols. Callers run the task
/// only for projects with XAML. Any read failure, including a file that another build is writing, makes the assembly
/// unverified; the task reports that through <see cref="Verified" /> and does not fail.
/// </remarks>
public sealed class VerifyAvaloniaXamlCompilationTask : ITask
{
    private const string CompiledXamlNamespace = "CompiledAvaloniaXaml";
    private const int ReadAttempts = 5;

    /// <summary>
    /// The assembly to inspect: the intermediate assembly, or with <see cref="MarkersOnly" /> any copy of it.
    /// </summary>
    [Required]
    public string AssemblyFile { get; set; } = string.Empty;

    /// <summary>
    /// The stamp that holds the module version id of the last assembly whose XAML compilation completed. It is
    /// ignored with <see cref="MarkersOnly" />.
    /// </summary>
    public string StampFile { get; set; } = string.Empty;

    /// <summary>
    /// Checks only for the compiled XAML types, for a copy of the intermediate assembly that has no stamp of its own.
    /// </summary>
    public bool MarkersOnly { get; set; }

    /// <summary>
    /// When <see langword="true" />, the caller has just completed the XAML compilation: the stamp is written for the
    /// assembly if it has the compiled XAML and reads the same twice, and is otherwise left untouched. When
    /// <see langword="false" />, the assembly is compared with the stamp.
    /// </summary>
    public bool Record { get; set; }

    /// <summary>
    /// Whether the assembly is verified, or, with <see cref="Record" />, whether the stamp was written.
    /// </summary>
    [Output]
    public bool Verified { get; set; }

    /// <summary>
    /// Why the assembly is not verified; empty when it is.
    /// </summary>
    [Output]
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Satisfies <see cref="ITask" />.
    /// </summary>
    public IBuildEngine BuildEngine { get; set; } = null!;

    /// <summary>
    /// Satisfies <see cref="ITask" />. This task never reads it.
    /// </summary>
    public ITaskHost HostObject { get; set; } = null!;

    /// <summary>
    /// Inspects the assembly and records or compares it as <see cref="Record" /> selects.
    /// </summary>
    /// <returns>
    /// Always <see langword="true" />; the outcome is in <see cref="Verified" />.
    /// </returns>
    public bool Execute()
    {
        var first = Inspect(AssemblyFile);
        if (first is null)
        {
            return Unverified("the assembly cannot be read");
        }

        if (!first.Value.HasCompiledXaml)
        {
            return Unverified("the assembly has no CompiledAvaloniaXaml types");
        }

        if (MarkersOnly)
        {
            Verified = true;
            return true;
        }

        if (string.IsNullOrWhiteSpace(StampFile))
        {
            return Unverified("no stamp file is given");
        }

        if (Record)
        {
            // Another build's Csc can replace the assembly between the XAML compiler's write and this read.
            var second = Inspect(AssemblyFile);
            if (second is null || second.Value != first.Value)
            {
                return Unverified("the assembly changed while it was being recorded");
            }

            if (!TryWriteStamp(first.Value.Mvid))
            {
                return Unverified("the stamp cannot be written");
            }

            Verified = true;
            return true;
        }

        var stamped = ReadStamp(StampFile);
        if (stamped is null)
        {
            return Unverified("no completed XAML compilation is recorded for it");
        }

        if (!string.Equals(stamped, first.Value.Mvid, StringComparison.Ordinal))
        {
            return Unverified("its module version id differs from the last completed XAML compilation");
        }

        Verified = true;
        return true;
    }

    private bool Unverified(string reason)
    {
        Verified = false;
        Reason = reason;
        return true;
    }

    private static AssemblyFacts? Inspect(string path)
    {
        for (var attempt = 1; attempt <= ReadAttempts; attempt++)
        {
            try
            {
                byte[] image;
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                           FileShare.ReadWrite | FileShare.Delete))
                {
                    image = new byte[stream.Length];
                    stream.ReadExactly(image);
                }

                using var peReader = new PEReader(ImmutableArray.Create(image));
                var metadata = peReader.GetMetadataReader();
                var mvid = metadata.GetGuid(metadata.GetModuleDefinition().Mvid).ToString("D");
                var hasCompiledXaml = false;
                foreach (var handle in metadata.TypeDefinitions)
                {
                    if (metadata.StringComparer.Equals(metadata.GetTypeDefinition(handle).Namespace,
                            CompiledXamlNamespace))
                    {
                        hasCompiledXaml = true;
                        break;
                    }
                }

                return new AssemblyFacts(mvid, hasCompiledXaml);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or
                                              BadImageFormatException or InvalidOperationException)
            {
                if (error is FileNotFoundException or DirectoryNotFoundException || attempt == ReadAttempts)
                {
                    return null;
                }

                Thread.Sleep(50 * attempt);
            }
        }

        return null;
    }

    private static string? ReadStamp(string path)
    {
        for (var attempt = 1; attempt <= ReadAttempts; attempt++)
        {
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);
                using var reader = new StreamReader(stream, Encoding.UTF8);
                var text = reader.ReadToEnd().Trim();
                return text.Length == 0 ? null : text;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                if (error is FileNotFoundException or DirectoryNotFoundException || attempt == ReadAttempts)
                {
                    return null;
                }

                Thread.Sleep(50 * attempt);
            }
        }

        return null;
    }

    private bool TryWriteStamp(string mvid)
    {
        // Replace atomically so that a concurrent reader sees either the old stamp or the new one. A stamp that
        // cannot be written leaves the assembly unverified, which costs one more compilation, never a wrong result.
        var directory = Path.GetDirectoryName(Path.GetFullPath(StampFile))!;
        var temporary = Path.Combine(directory, Path.GetFileName(StampFile) + "." + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(temporary, mvid + Environment.NewLine, new UTF8Encoding(false));
            File.Move(temporary, StampFile, overwrite: true);
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            try
            {
                File.Delete(temporary);
            }
            catch (Exception cleanupError) when (cleanupError is IOException or UnauthorizedAccessException)
            {
                // The temporary file has a unique name and is never read.
            }

            return false;
        }
    }

    private readonly record struct AssemblyFacts(string Mvid, bool HasCompiledXaml);
}
