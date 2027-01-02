using System.Collections.Generic;
using NUnit.Framework;

namespace Common
{
    public static class Extensions
    {
        public static IEnumerable<object[]> ProvideArg()
        {
            Assert.That(new object(), Is.Not.Null);
            yield return new object[] { "123" };
            yield return new object[] { "456" };
        }
    }
}
