# Issue 3957

Repro for [nunit/nunit#3957](https://github.com/nunit/nunit/issues/3957): `Assert.Fail` in `TearDown` shows the message twice. The code is the same as in [nunit3-vs-adapter.issues Issue871](https://github.com/nunit/nunit3-vs-adapter.issues/tree/master/Issue871).

```
dotnet test -p:NUnitVersion=4.3.2 -- NUnit.AgentMode=Off
dotnet test -- NUnit.AgentMode=Off
```

`-p:NUnitVersion=` sets the framework version (default 5.1.0). `dump.runsettings` turns on the adapter's XML dump (`-s dump.runsettings`), written to `bin/Debug/net10.0/Dump`.

Results with NUnit3TestAdapter 6.4.0 (engine 3.23) on net10.0 (2027-01-02):

| NUnit                             | Message                                                            |
|-----------------------------------|--------------------------------------------------------------------|
| 3.13.2, 3.14.0, 4.0.1–4.3.2       | `Test failed!` + `TearDown : [...] Test failed!`                   |
| 4.4.0, 4.5.1, 4.6.1, 5.0.0, 5.1.0 | `Test failed!` only                                                |

The duplicate came from the framework's result XML, not the engine or the adapter. Fixed in 4.4.0 by [nunit/nunit#4979](https://github.com/nunit/nunit/pull/4979).
