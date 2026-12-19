using NUnit.Framework;

[assembly: Parallelizable(ParallelScope.Children)]
[assembly: LevelOfParallelism(2)]

namespace StopRepro;

// 20 tests of 2 seconds each, 2 at a time. Each test writes when it starts and ends to the file named by
// the STOP_REPRO_LOG environment variable.
public class SlowTests
{
    private static readonly string LogPath = Environment.GetEnvironmentVariable("STOP_REPRO_LOG") ?? "stop-repro.log";
    private static readonly object LogLock = new();

    public static IEnumerable<int> Numbers() => Enumerable.Range(1, 20);

    [TestCaseSource(nameof(Numbers))]
    public void Slow(int number)
    {
        Write($"start {number}");
        Thread.Sleep(2000);
        Write($"end {number}");
    }

    private static void Write(string text)
    {
        lock (LogLock)
            File.AppendAllText(LogPath, $"{DateTime.Now:HH:mm:ss.fff} {text}{Environment.NewLine}");
    }
}
