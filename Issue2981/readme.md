# Issue 2981

Repro for [nunit/nunit#2981](https://github.com/nunit/nunit/issues/2981): `Assert.AreEqual(4, obj)` fails where xUnit `Assert.Equal(4, obj)` passes, when the type has `==` and an implicit conversion from `int`.

`OpsOnly` has only the operators and the implicit conversion. `WithEquals` also overrides `Equals` and implements `IEquatable<T>`. Run `dotnet test`. 8 of 12 tests fail, by design.

Results with NUnit 5.1.0 and xunit.assert 2.9.3 (2027-01-02):

| Assertion                                   | OpsOnly | WithEquals |
|---------------------------------------------|---------|------------|
| `obj == 4`                                  | pass    | pass       |
| `ClassicAssert.AreEqual(4, obj)`            | fail    | fail       |
| `ClassicAssert.AreEqual(obj, 4)` (reversed) | fail    | fail       |
| `Assert.That(obj, Is.EqualTo(4))`           | fail    | fail       |
| `Assert.That(obj, Is.EqualTo((T)4))`        | fail    | pass       |
| xUnit `Assert.Equal(4, obj)`                | fail    | pass       |

Neither framework uses `operator ==`. xUnit's `Assert.Equal<T>(T expected, T actual)` lets the compiler infer `T = WithEquals` and convert `4` at compile time. NUnit types expected and actual separately, so the workaround is to cast the expected value and override `Equals`.
