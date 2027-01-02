using NUnit.Framework;

namespace ProjectA
{
    [TestFixture]
    public class TestsA
    {
        [TestCaseSource(typeof(Common.Extensions), nameof(Common.Extensions.ProvideArg))]
        public void TestA(string arg)
        {
        }
    }
}
