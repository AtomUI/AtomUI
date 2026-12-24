using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Avalonia;

// With two arguments, initializes that one type before anything else in a fresh process.
if (args.Length == 2)
{
    try
    {
        RuntimeHelpers.RunClassConstructor(Assembly.Load(args[0]).GetType(args[1], true)!.TypeHandle);
        return 0;
    }
    catch (Exception error)
    {
        while (error.InnerException is not null)
        {
            error = error.InnerException;
        }
        Console.WriteLine(error);
        // These services exist only after an application has started, so the type cannot be checked this way.
        return error is InvalidOperationException &&
               (error.Message.Contains("IPlatformRenderInterface", StringComparison.Ordinal) ||
                error.Message.Contains("ICursorFactory", StringComparison.Ordinal))
            ? 2
            : 1;
    }
}

var types = Directory.GetFiles(AppContext.BaseDirectory, "AtomUI*.dll")
                     .Select(Assembly.LoadFrom)
                     .SelectMany(assembly => assembly.GetTypes())
                     .Where(type => type is { TypeInitializer: not null, ContainsGenericParameters: false } &&
                                    typeof(AvaloniaObject).IsAssignableFrom(type))
                     .ToArray();
var failures = new ConcurrentBag<string>();
var unavailable = 0;
Parallel.ForEach(types, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, type =>
{
    var start = new ProcessStartInfo(Environment.ProcessPath!) { RedirectStandardOutput = true };
    start.ArgumentList.Add(type.Assembly.GetName().Name!);
    start.ArgumentList.Add(type.FullName!);
    using var process = Process.Start(start)!;
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode == 2)
    {
        Interlocked.Increment(ref unavailable);
    }
    else if (process.ExitCode != 0)
    {
        failures.Add($"{type.FullName} exited with {process.ExitCode}: {output.Trim()}");
    }
});
foreach (var failure in failures.Order(StringComparer.Ordinal))
{
    Console.WriteLine(failure);
}
Console.WriteLine($"INITIALIZATION types={types.Length} platform={unavailable} failures={failures.Count}");
return types.Length > 0 && failures.IsEmpty ? 0 : 1;
