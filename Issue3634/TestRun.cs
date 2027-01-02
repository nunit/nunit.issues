using NUnit.Framework.Api;
using NUnit;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

namespace Issue3634;

// Runs the tests in this assembly and collects one line per test case.
// Uses the settings from the issue, or no settings at all when defaults is true (issue 2922).
public sealed class TestRun : ITestListener
{
    public List<string> Lines { get; } = [];

    public void Run(bool defaults)
    {
        var runner = new NUnitTestAssemblyRunner(new DefaultTestAssemblyBuilder());
        var settings = defaults ? new Dictionary<string, object>() : new Dictionary<string, object>
        {
            [FrameworkPackageSettings.NumberOfTestWorkers] = 0,
            [FrameworkPackageSettings.SynchronousEvents] = true,
            [FrameworkPackageSettings.RunOnMainThread] = true,
        };
        runner.Load(typeof(Tests).Assembly, settings);
        runner.Run(this, TestFilter.Empty);
    }

    public void TestFinished(ITestResult result)
    {
        if (result.Test.IsSuite)
            return;
        var message = result.Message?.Split('\n')[0];
        var line = $"{result.Test.Name}: {result.ResultState} {message}";
        Lines.Add(line);
        Console.WriteLine("[Issue3634] " + line);
    }

    public void TestStarted(ITest test) { }
    public void TestOutput(TestOutput output) { }
    public void SendMessage(TestMessage message) { }
}
