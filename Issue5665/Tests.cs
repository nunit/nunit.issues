using System.Collections;
using System.Collections.Immutable;
using NUnit.Framework;
using NUnit.Framework.Internal;

namespace Issue5665;

// https://github.com/nunit/nunit/issues/5665
public class Tests
{
    [TestCaseSource(nameof(CollectionCompatibilitySource))]
    public void WorksWithCollectionsOfSameTypes<T>(T actual, T expected)
        where T : IEnumerable
    {
        Assert.That(actual, Is.EquivalentTo(expected));
    }

    private static IEnumerable<TestCaseParameters> CollectionCompatibilitySource()
    {
        yield return new TestCaseData<HashSet<string>>(
            new HashSet<string>(["presto", "abracadabra", "hocuspocus"]),
            new HashSet<string>(["presto", "abracadabra", "hocuspocus"]));

        var numbers = Enumerable.Range(1, 3).ToList();
        yield return new TestCaseData<ImmutableDictionary<int, int>>(
            numbers.ToImmutableDictionary(t => t),
            numbers.ToImmutableDictionary(t => t));

        var message3 = new object();
        Tuple<int, object>[] actual = [new(1, message3)];
        Tuple<int, object>[] expected = [new(1, message3)];
        yield return new TestCaseData(actual, expected);
    }
}
