#!/usr/bin/env sh
set -eu
dotnet build services/hub/Aiva.Hub.sln --configuration Release
(cd services/agent && uv run --group dev python -m compileall -q aiva_agent)
(cd services/voice && uv run --group dev python -m compileall -q aiva_voice)
(cd apps/desktop && npm run build)
if command -v cargo >/dev/null 2>&1; then (cd apps/desktop/src-tauri && cargo check); else echo "Rust/Cargo missing; native Tauri build skipped."; fi

