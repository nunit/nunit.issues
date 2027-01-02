# Issue 4057

Repro for [nunit/nunit#4057](https://github.com/nunit/nunit/issues/4057): with several assemblies in one console run, `--explore` loses the test cases of the second assembly when a `TestCaseSource` method calls `Assert.That`.

`ProjectA` and `ProjectB` are net462 test assemblies. Both use `Common/Extensions.cs`, whose source method calls `Assert.That` before it yields. The NUnit version is set with `-p:NUnitVersion=<version>` (default 5.1.0). Each version builds to `bin/<version>/`.

```
dotnet build Issue4057.slnx -p:NUnitVersion=3.10.0
./run.sh ~/.nuget/packages/nunit.consolerunner/3.22.0/tools/nunit3-console.exe 3.10.0
```

Results, assemblies given as A then B (2027-01-02):

| Console           | NUnit  | Process model     | ProjectB cases            |
|-------------------|--------|-------------------|---------------------------|
| 3.10.0            | 3.10.0 | default           | missing (`TestB` only)    |
| 3.10.0            | 3.10.0 | Separate          | ok                        |
| 3.22.0            | 3.10.0 | default           | missing (`TestB` only)    |
| 3.22.0            | 3.11.0 | default           | missing (`TestB` only)    |
| 3.22.0            | 3.12.0 | default           | ok                        |
| 3.22.0            | 3.14.0 | default           | ok                        |
| 3.22.0            | 5.1.0  | default, Separate, InProcess | ok, also order B then A |
| 4.0.0-beta.1.45   | 3.10.0 | default           | ok                        |
| 4.0.0-beta.1.45   | 5.1.0  | default           | ok, also order B then A   |

The framework fix is in 3.12: [nunit/nunit#2740](https://github.com/nunit/nunit/pull/2740) ([nunit/nunit#2614](https://github.com/nunit/nunit/issues/2614)) clears the `CallContext` around each `FrameworkController` action, so the `TestExecutionContext` from the first assembly no longer flows into the second.
