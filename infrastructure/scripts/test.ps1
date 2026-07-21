$ErrorActionPreference = "Stop"
dotnet test services/hub/Aiva.Hub.sln
Push-Location services/agent
try { uv run --group dev pytest } finally { Pop-Location }
Push-Location services/voice
try { uv run --group dev pytest } finally { Pop-Location }
Push-Location apps/desktop
try { npm run check; npm run lint; npm run format:check } finally { Pop-Location }

