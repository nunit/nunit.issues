using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using NUnit.Framework.Internal;

public class Tests
{
    public static IEnumerable<int> OneArg() => [1, 2];

    [TestCaseSource(nameof(OneArg)), Author("Kalyani"), Description("Hi")]
    public void TestPropertyRetrieval(int _)
    {
        var test = TestContext.CurrentContext.Test;
        Assert.Multiple(() =>
        {
            Assert.That(test.AllPropertyValues(PropertyNames.Author).First(), Is.EqualTo("Kalyani"));
            Assert.That(test.AllPropertyValues(PropertyNames.Description).First(), Is.EqualTo("Hi"));
            // The original report's access: the test case itself still has no Author property.
            Assert.That(test.Properties.Get(PropertyNames.Author), Is.Null);
        });
    }

    [TearDown]
    public void TearDown()
    {
        var author = TestContext.CurrentContext.Test.AllPropertyValues(PropertyNames.Author).FirstOrDefault();
        TestContext.Out.WriteLine($"TearDown Author: {author}");
        Assert.That(author, Is.EqualTo("Kalyani"));
    }
}
