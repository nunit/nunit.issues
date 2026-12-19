using NUnit.Framework;

namespace StopRepro.NonParallelizable;

// Variant with [NonParallelizable] on the test cases and no other parallel attributes:
// 20 tests of 2 seconds each, run one at a time.
public class SlowTests
{
    private static readonly string LogPath = Environment.GetEnvironmentVariable("STOP_REPRO_LOG") ?? "stop-repro.log";
    private static readonly object LogLock = new();

    public static IEnumerable<int> Numbers() => Enumerable.Range(1, 20);

    [NonParallelizable]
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
