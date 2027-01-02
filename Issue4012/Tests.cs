using System.IO;
using System.Runtime.Remoting.Messaging;
using System.Threading;
using System.Web;
using NUnit.Framework;

namespace Issue4012
{
    // Values set in OneTimeSetUp, read in the tests.
    public class CallContextTests
    {
        private static readonly ThreadLocal<string> ThreadLocalValue = new ThreadLocal<string>();
        private const string Expected = "some value";
        private const string Key = "test-ctx-key";

        [OneTimeSetUp]
        public void SetupFixture()
        {
            CallContext.HostContext = Expected;
            ThreadLocalValue.Value = Expected;
            CallContext.LogicalSetData(Key, Expected);
        }

        [Test]
        public void HostContext() => Assert.That(CallContext.HostContext, Is.EqualTo(Expected));

        [Test]
        public void ThreadLocal() => Assert.That(ThreadLocalValue.Value, Is.EqualTo(Expected));

        [Test]
        public void LogicalSetData() => Assert.That(CallContext.LogicalGetData(Key), Is.EqualTo(Expected));
    }

    // The reporter's real case: HttpContext.Current is stored in CallContext.HostContext.
    public class HttpContextTests
    {
        [OneTimeSetUp]
        public void SetupFixture()
        {
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://localhost/", ""),
                new HttpResponse(new StringWriter()));
        }

        [Test]
        public void HttpContextCurrent() => Assert.That(HttpContext.Current, Is.Not.Null);
    }
}
