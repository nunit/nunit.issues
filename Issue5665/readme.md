# Issue 5665

Repro for [nunit/nunit#5665](https://github.com/nunit/nunit/issues/5665): some `TestCaseSource` arguments break the grouping in Test Explorer.

`dump.runsettings` turns on the adapter's `UseHierarchyProperty`, which fixes the grouping. Remove that line to see the problem. `te-dump` has the Test Explorer trees with the default settings and with `UseHierarchyProperty` on.
