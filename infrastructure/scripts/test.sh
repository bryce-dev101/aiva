#!/usr/bin/env sh
set -eu
dotnet test services/hub/Aiva.Hub.sln
(cd services/agent && uv run --group dev pytest)
(cd services/voice && uv run --group dev pytest)
(cd apps/desktop && npm run check && npm run lint && npm run format:check)

