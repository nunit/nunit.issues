# Issue 4012

Repro for issue 4012 in nunit/nunit: a value set in `CallContext.HostContext` (and so `HttpContext.Current`) in `OneTimeSetUp` is null in the test. .NET Framework only.

```
dotnet test -p:NUnitVersion=3.12.0 -- NUnit.AgentMode=Off
dotnet test -- NUnit.AgentMode=Off
```

`-p:NUnitVersion=` sets the framework version (default 5.1.0).

Results with NUnit3TestAdapter 6.4.0 on net462 (2027-01-02):

| Test               | 3.12.0 | 3.13.2 | 5.1.0 |
|--------------------|--------|--------|-------|
| HostContext        | Pass   | Fail   | Fail  |
| HttpContextCurrent | Pass   | Fail   | Fail  |
| ThreadLocal        | Pass   | Pass   | Pass  |
| LogicalSetData     | Pass   | Pass   | Pass  |

Since 3.13 each test runs inside `ExecutionContext.Run` (`ContextUtils.DoIsolated`), and the captured execution context does not carry the illogical call context, where `HostContext` is stored.
