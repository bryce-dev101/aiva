#!/usr/bin/env sh
set -eu
case "${1:-hub}" in
  hub) dotnet run --project services/hub/src/Aiva.Hub.Api ;;
  agent) cd services/agent && uv run uvicorn aiva_agent.main:app --host 127.0.0.1 --port 5080 --reload ;;
  voice) cd services/voice && uv run uvicorn aiva_voice.main:app --host 127.0.0.1 --port 5090 --reload ;;
  desktop) cd apps/desktop && npm run tauri dev ;;
  *) echo "usage: $0 hub|agent|voice|desktop" >&2; exit 2 ;;
esac

