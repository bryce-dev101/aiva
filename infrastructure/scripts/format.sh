#!/usr/bin/env sh
set -eu
dotnet format services/hub/Aiva.Hub.sln
(cd services/agent && uv run --group dev ruff format . && uv run --group dev ruff check --fix .)
(cd services/voice && uv run --group dev ruff format . && uv run --group dev ruff check --fix .)
(cd apps/desktop && npm run format)

