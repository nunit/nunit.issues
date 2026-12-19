using NUnit.Framework;

namespace StopRepro.NoAttributes;

// Variant without any parallel attributes: 5 fixtures with 4 tests of 2 seconds each, run one at a time.
// Each fixture also logs its OneTimeSetUp and OneTimeTearDown, to show whether fixtures that had not
// started at Stop still run them.
public abstract class SlowFixture
{
    [OneTimeSetUp]
    public void OneTimeSetUp() => Log.Write($"setup {GetType().Name}");

    [OneTimeTearDown]
    public void OneTimeTearDown() => Log.Write($"teardown {GetType().Name}");

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    public void Slow(int number)
    {
        Log.Write($"start {GetType().Name}.{number}");
        Thread.Sleep(2000);
        Log.Write($"end {GetType().Name}.{number}");
    }
}

public class Fixture1 : SlowFixture;
public class Fixture2 : SlowFixture;
public class Fixture3 : SlowFixture;
public class Fixture4 : SlowFixture;
public class Fixture5 : SlowFixture;

internal static class Log
{
    private static readonly string LogPath = Environment.GetEnvironmentVariable("STOP_REPRO_LOG") ?? "stop-repro.log";
    private static readonly object LogLock = new();

    public static void Write(string text)
    {
        lock (LogLock)
            File.AppendAllText(LogPath, $"{DateTime.Now:HH:mm:ss.fff} {text}{Environment.NewLine}");
    }
}
