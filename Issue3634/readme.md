# Issue 3634 and 2922

Repro for [nunit/nunit#3634](https://github.com/nunit/nunit/issues/3634): async tests fail under Blazor WebAssembly. Also shows [nunit/nunit#2922](https://github.com/nunit/nunit/issues/2922): the runner fails with default settings.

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

## Default settings (nunit/nunit#2922)

Open http://localhost:5634/?defaults to run without any settings. With NUnit 5.1.0 the run fails before any test result is reported:

```
System.Threading.ThreadStateException: Thread has not been started.
   at System.Threading.Thread.Join()
   at NUnit.Framework.Internal.Execution.EventPump`2.Stop()
   at NUnit.Framework.Internal.Execution.EventPump`2.Dispose()
   at NUnit.Framework.Api.NUnitTestAssemblyRunner.OnRunCompleted(Object sender, EventArgs e)
```

The event pump thread cannot start on single-threaded WebAssembly, so `SynchronousEvents`, `RunOnMainThread` and `NumberOfTestWorkers=0` must still be set by hand.
