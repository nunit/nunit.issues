using NUnit.Framework;

namespace Tests
{
    // Not a fixture. Its base type is in Lib.dll, which is removed after the build,
    // so Assembly.GetTypes() throws ReflectionTypeLoadException for this type.
    public class BrokenType : Lib.Base { }

    // Unrelated to BrokenType. Should still be discovered and run.
    public class Fixture
    {
        [Test]
        public void UnrelatedTest() => Assert.Pass();
    }
}
