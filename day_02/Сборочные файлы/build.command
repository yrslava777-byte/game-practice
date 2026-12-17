#!/bin/sh
set -eu
cd -- "$(dirname -- "$0")/.."
dotnet build DodgeTheCreeps.csproj
