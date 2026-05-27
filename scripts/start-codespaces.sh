#!/usr/bin/env bash
set -euo pipefail

npm run build

rm -rf src/Library.Api/wwwroot/admin src/Library.Api/wwwroot/m
mkdir -p src/Library.Api/wwwroot/admin src/Library.Api/wwwroot/m
cp -R apps/admin/dist/. src/Library.Api/wwwroot/admin/
cp -R apps/mobile/dist/. src/Library.Api/wwwroot/m/

export Database__Provider=Sqlite
export ConnectionStrings__DefaultConnection="Data Source=library-codespaces.db"
export ASPNETCORE_URLS="http://0.0.0.0:5137"

dotnet run --project src/Library.Api
