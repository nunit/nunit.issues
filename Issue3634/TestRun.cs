using NUnit.Framework.Api;
using NUnit;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

namespace Issue3634;

// Runs the tests in this assembly with the settings from the issue and collects one line per test case.
public sealed class TestRun : ITestListener
{
    public List<string> Lines { get; } = [];

    public void Run()
    {
        var runner = new NUnitTestAssemblyRunner(new DefaultTestAssemblyBuilder());
        var settings = new Dictionary<string, object>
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
