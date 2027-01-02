using Microsoft.VisualStudio.TestTools.UnitTesting;
using N = NUnit.Framework;

[assembly: DoNotParallelize]

[TestClass]
public class Tests
{
    // Each test fails one NUnit assert. If results accumulate in a shared
    // context, later tests report "Multiple failures" with earlier messages.
    [TestMethod] public void T1() => N.Assert.That(1, N.Is.EqualTo(2), "first");
    [TestMethod] public void T2() => N.Assert.That(1, N.Is.EqualTo(2), "second");
    [TestMethod] public void T3() => N.Assert.That(1, N.Is.EqualTo(2), "third");

    // The reporter's pattern: catch the NUnit exception and keep going.
    [TestMethod] public void T4_Caught()
    {
        try { N.Assert.That(1, N.Is.EqualTo(2), "caught"); } catch (N.AssertionException) { }
        var result = NUnit.Framework.Internal.TestExecutionContext.CurrentContext.CurrentResult;
        System.Console.WriteLine($"T4 assertion results in context: {result.AssertionResults.Count}");
    }
    [TestMethod] public void T5_AfterCaught()
    {
        var result = NUnit.Framework.Internal.TestExecutionContext.CurrentContext.CurrentResult;
        Assert.AreEqual(0, result.AssertionResults.Count, "leftover: " + string.Join(" | ", result.AssertionResults));
    }
}

[TestClass]
public class SameTest
{
    [TestMethod] public void TwoCaughtInOneTest()
    {
        try { N.Assert.That(1, N.Is.EqualTo(2), "a"); } catch (N.AssertionException) { }
        try { N.Assert.That(1, N.Is.EqualTo(3), "b"); } catch (N.AssertionException e) { System.Console.WriteLine("SECOND: " + e.Message.Split('\n')[0].Trim()); }
    }
}
