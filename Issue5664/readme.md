# Issue 5664

Repro for [nunit/nunit#5664](https://github.com/nunit/nunit/issues/5664): `StopRun()` in a parallel run still runs every queued test.

| Project                       | What it is                                                                                         |
|-------------------------------|----------------------------------------------------------------------------------------------------|
| `StopRepro`                   | The repro from the issue, as is: 20 tests of 2 s, `Parallelizable(Children)`, `LevelOfParallelism(2)` |
| `StopRepro.NoAttributes`      | No parallel attributes: 5 fixtures with 4 tests of 2 s, with logged `OneTimeSetUp`/`OneTimeTearDown` |
| `StopRepro.NonParallelizable` | `[NonParallelizable]` on the 20 test cases, no other parallel attributes                           |
| `StopDriver`                  | Runs the test assemblies through `vstest.console` the way Test Explorer does, and cancels after a delay |

The test projects use NUnit 5.0.0 by default. Build with `-p:NUnitVersion=5.1.0-beta.1` to try another version.

Run:

```
dotnet build Issue5664.slnx
dotnet StopDriver/bin/Debug/net10.0/StopDriver.dll 5 StopRepro/bin/Debug/net10.0/StopRepro.dll StopRepro.NoAttributes/bin/Debug/net10.0/StopRepro.NoAttributes.dll StopRepro.NonParallelizable/bin/Debug/net10.0/StopRepro.NonParallelizable.dll
```

The driver waits for the first test to start, cancels the run 5 s later, and prints a summary and the log of each assembly.

Results, adapter 6.4.0 (full output in `results-5.0.0.txt` and `results-5.1.0-beta.1.txt`):

| Project                       | NUnit         | Tests started after Stop | Run ended after Stop |
|-------------------------------|---------------|--------------------------|----------------------|
| `StopRepro`                   | 5.0.0         | 14 (all the rest)        | 15.2 s               |
| `StopRepro.NoAttributes`      | 5.0.0         | 0, no fixture setups     | 1.1 s                |
| `StopRepro.NonParallelizable` | 5.0.0         | 0                        | 1.1 s                |
| `StopRepro`                   | 5.1.0-beta.1  | 0                        | 1.2 s                |
| `StopRepro.NoAttributes`      | 5.1.0-beta.1  | 0, no fixture setups     | 1.2 s                |
| `StopRepro.NonParallelizable` | 5.1.0-beta.1  | 0                        | 1.2 s                |

`te-dump/5.0.0` has the Test Explorer tree after Run All and Cancel in Visual Studio for `StopRepro` on NUnit 5.0.0, with the test log.
