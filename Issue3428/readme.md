# Issue 3428

Repro for [nunit/nunit#3428](https://github.com/nunit/nunit/issues/3428): `Author` and `Description` on a `TestCaseSource` method are not on the individual test case.

The attributes still go on the parameterized method suite, so `TestContext.CurrentContext.Test.Properties` of a test case has no `Author`. Since NUnit 4.2 ([nunit/nunit#4583](https://github.com/nunit/nunit/pull/4583)), `TestContext.CurrentContext.Test.AllPropertyValues(PropertyNames.Author)` walks up the hierarchy and finds it, both in the test and in `TearDown`.

Run `dotnet test`. Both test cases pass with NUnit 5.1.0 (2027-01-02).
