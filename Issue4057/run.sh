#!/bin/sh
# Explore ProjectA and ProjectB in one console run. Build first:
#   dotnet build Issue4057.slnx -p:NUnitVersion=3.10.0   (or 5.1.0, the default)
# Usage: ./run.sh <path to nunit3-console.exe or nunit-console.exe> <NUnit version> [extra console options]
console=$1; v=$2; shift 2
"$console" --noh --noresult --explore "$@" \
  ProjectA/bin/$v/Debug/net462/ProjectA.dll ProjectB/bin/$v/Debug/net462/ProjectB.dll
