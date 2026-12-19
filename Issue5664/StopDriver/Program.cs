using System.Runtime.InteropServices;
using Microsoft.TestPlatform.VsTestConsole.TranslationLayer;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Logging;

// Runs each test assembly the way Test Explorer does, through vstest.console, and cancels the run
// (Stop in Test Explorer) after a delay. The tests write to the log named by STOP_REPRO_LOG; this
// program adds a "STOP" line and a "run ended" line to the same log, then prints a summary.
//
// Usage: StopDriver <stop delay in seconds> <test assembly>...

var stopAfter = TimeSpan.FromSeconds(double.Parse(args[0], System.Globalization.CultureInfo.InvariantCulture));
string vstestConsole = FindVsTestConsole();
Console.WriteLine($"vstest.console: {vstestConsole}");

foreach (string assembly in args.Skip(1).Select(Path.GetFullPath))
{
    string log = Path.ChangeExtension(assembly, ".stop.log");
    File.Delete(log);
    Environment.SetEnvironmentVariable("STOP_REPRO_LOG", log);

    var wrapper = new VsTestConsoleWrapper(vstestConsole, new ConsoleParameters());
    wrapper.StartSession();

    var handler = new RunHandler();
    var run = Task.Run(() => wrapper.RunTests([assembly], "<RunSettings><NUnit><DumpXmlTestResults>true</DumpXmlTestResults></NUnit></RunSettings>", handler));

    // Wait for the first test to start, so the delay is measured from the start of the tests, not from
    // the start of vstest.console.
    while (!File.Exists(log))
        Thread.Sleep(10);
    Thread.Sleep(stopAfter);

    Write(log, "STOP");
    DateTime stop = DateTime.Now;
    wrapper.CancelTestRun();
    run.Wait();
    Write(log, "run ended");
    DateTime ended = DateTime.Now;
    wrapper.EndSession();

    Summarize(Path.GetFileNameWithoutExtension(assembly), File.ReadAllLines(log), ended - stop);
}

static void Summarize(string name, string[] lines, TimeSpan endedAfterStop)
{
    int stopIndex = Array.FindIndex(lines, l => l.EndsWith(" STOP", StringComparison.Ordinal));
    int Count(IEnumerable<string> part, string word) => part.Count(l => l.Split(' ')[1] == word);

    Console.WriteLine();
    Console.WriteLine($"== {name}");
    Console.WriteLine($"tests started before Stop:   {Count(lines.Take(stopIndex), "start")}");
    Console.WriteLine($"tests started after Stop:    {Count(lines.Skip(stopIndex), "start")}");
    Console.WriteLine($"fixture setups after Stop:   {Count(lines.Skip(stopIndex), "setup")}");
    Console.WriteLine($"fixture teardowns after Stop: {Count(lines.Skip(stopIndex), "teardown")}");
    Console.WriteLine($"run ended {endedAfterStop.TotalSeconds:F1} s after Stop");
    Console.WriteLine("log:");
    foreach (string line in lines)
        Console.WriteLine("  " + line);
}

static void Write(string log, string text) =>
    File.AppendAllText(log, $"{DateTime.Now:HH:mm:ss.fff} {text}{Environment.NewLine}");

// vstest.console.dll of the newest SDK next to the running dotnet.
static string FindVsTestConsole()
{
    string dotnetRoot = Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", ".."));
    return Directory.GetDirectories(Path.Combine(dotnetRoot, "sdk"))
        .Select(sdk => Path.Combine(sdk, "vstest.console.dll"))
        .Where(File.Exists)
        .OrderBy(path => Version.TryParse(Path.GetFileName(Path.GetDirectoryName(path))?.Split('-')[0], out var v) ? v : new Version())
        .Last();
}

internal sealed class RunHandler : ITestRunEventsHandler
{
    private readonly List<TestResult> _results = [];

    public void HandleTestRunComplete(TestRunCompleteEventArgs testRunCompleteArgs, TestRunChangedEventArgs? lastChunkArgs, ICollection<AttachmentSet>? runContextAttachments, ICollection<string>? executorUris)
    {
        HandleTestRunStatsChange(lastChunkArgs);
        string outcomes = string.Join(", ", _results.GroupBy(r => r.Outcome).Select(g => $"{g.Key} {g.Count()}"));
        Console.WriteLine($"run complete, cancelled: {testRunCompleteArgs.IsCanceled}, results reported: {_results.Count} ({outcomes})");
    }

    public void HandleTestRunStatsChange(TestRunChangedEventArgs? testRunChangedArgs)
    {
        if (testRunChangedArgs?.NewTestResults is not null)
            _results.AddRange(testRunChangedArgs.NewTestResults);
    }

    public int LaunchProcessWithDebuggerAttached(TestProcessStartInfo testProcessStartInfo) => -1;

    public void HandleLogMessage(TestMessageLevel level, string? message)
    {
        if (level != TestMessageLevel.Informational)
            Console.WriteLine($"{level}: {message}");
    }

    public void HandleRawMessage(string rawMessage)
    {
    }
}
