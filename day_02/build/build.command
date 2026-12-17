#!/bin/sh
set -eu
cd -- "$(dirname -- "$0")/.."
dotnet build project/DodgeTheCreeps.csproj
