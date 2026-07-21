$ErrorActionPreference = "Stop"
dotnet format services/hub/Aiva.Hub.sln
Push-Location services/agent
try { uv run --group dev ruff format .; uv run --group dev ruff check --fix . } finally { Pop-Location }
Push-Location services/voice
try { uv run --group dev ruff format .; uv run --group dev ruff check --fix . } finally { Pop-Location }
Push-Location apps/desktop
try { npm run format } finally { Pop-Location }

