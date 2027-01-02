# Issue 3634

Repro for [nunit/nunit#3634](https://github.com/nunit/nunit/issues/3634): async tests fail under Blazor WebAssembly.

The home page runs the tests in `Tests.cs` with `NUnitTestAssemblyRunner` and the settings from the issue (`NumberOfTestWorkers=0`, `SynchronousEvents`, `RunOnMainThread`), and lists one result per test.

```
dotnet run --urls http://localhost:5634
```

Open http://localhost:5634/ in a browser. `-p:NUnitVersion=` sets the framework version (default 5.1.0).

Results with NUnit 5.1.0 on net10.0 in Chrome (2027-01-02):

| Test                                          | Result                                                                           |
|-----------------------------------------------|----------------------------------------------------------------------------------|
| `Sync`                                        | Passed                                                                           |
| `AsyncCompleted` (`await Task.CompletedTask`) | Passed                                                                           |
| `AsyncYield` (`await Task.Yield()`)           | Error: `PlatformNotSupportedException : Cannot wait on monitors on this runtime.` |
| `AsyncDelay` (the test from the issue)        | Error: same                                                                      |

The framework blocks on async tests (`AsyncToSyncAdapter.Await` ends in `TaskAwaitAdapter.BlockUntilCompleted`), which single-threaded WebAssembly does not allow. Same root cause as [nunit/nunit#2922](https://github.com/nunit/nunit/issues/2922).
