#!/bin/sh
set -e

update-ca-certificates

exec su app -s /bin/sh -c "dotnet TramsDataApi.dll"
