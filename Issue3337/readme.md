# Issue 3337

Repro for [nunit/nunit#3337](https://github.com/nunit/nunit/issues/3337): NUnit asserts used in MSTest tests (run by vstest) accumulate failures across tests.

Outside an NUnit run, every assert goes to NUnit's fallback `AdhocContext`. If the runner runs each test in the same execution flow, that context and its failures carry over to the next test.

`T1`–`T3` each fail one NUnit assert. `T4_Caught` catches its own failure and prints how many assertion results are in the context. `T5_AfterCaught` fails if any are left over. `TwoCaughtInOneTest` shows that failures caught inside one test still accumulate, which is by design.

```
dotnet test --logger "console;verbosity=detailed"
dotnet test -p:MSTestVersion=3.6.1 --logger "console;verbosity=detailed"
```

`-p:NUnitVersion=` changes the NUnit version. Results on net10.0 and net462, parallel execution off (2027-01-02):

| MSTest | NUnit  | Results in T4's context | Leak between tests |
|--------|--------|-------------------------|--------------------|
| 3.6.1  | 3.11.0 | 4 (T1–T3 + own)         | yes                |
| 3.6.1  | 5.1.0  | 4                       | yes                |
| 4.0.2  | 3.11.0 | 1 (own only)            | no                 |
| 4.0.2  | 5.1.0  | 1                       | no                 |

MSTest 4 runs each test on its own captured `ExecutionContext`, so nothing leaks. On older MSTest, create a `new TestExecutionContext.IsolatedContext()` in `[TestInitialize]` and dispose it in `[TestCleanup]`.
