#!/bin/sh
set -e

echo "Waiting for SQL Server..."
sleep 10

exec dotnet POS.API.dll
