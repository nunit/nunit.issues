using NUnit.Framework;

namespace ProjectB
{
    [TestFixture]
    public class TestsB
    {
        [TestCaseSource(typeof(Common.Extensions), nameof(Common.Extensions.ProvideArg))]
        public void TestB(string arg)
        {
        }
    }
}
