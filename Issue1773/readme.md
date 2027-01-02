# Issue 1773

Repro for issue 1773 in nunit/nunit: one type that cannot be loaded hides every test in the assembly.

`Tests.cs` has `BrokenType : Lib.Base` and an unrelated fixture with one passing test. `Lib.dll` is deleted after the build, so `Assembly.GetTypes()` throws `ReflectionTypeLoadException`.

```
dotnet build
dotnet test -- NUnit.AgentMode=Off
nunit3-console --noh --noresult Tests/bin/Debug/net462/Tests.dll
```

`-p:NUnitVersion=` sets the framework version (default 5.1.0).

Results with NUnit 5.1.0 (2027-01-02):

| Runner                                        | Result                                                                  |
|-----------------------------------------------|-------------------------------------------------------------------------|
| nunit3-console 3.22 (net462)                  | `Invalid : Tests.dll`, "Unable to load one or more of the requested types", 0 tests |
| dotnet test, adapter 6.4.0 (net10.0, net462)  | "No test is available in Tests.dll", no error                           |

The message never names the missing assembly `Lib`.
