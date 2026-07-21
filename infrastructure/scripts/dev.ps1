param([ValidateSet("hub", "agent", "voice", "desktop")][string]$Service = "hub")
$ErrorActionPreference = "Stop"
switch ($Service) {
    "hub" { dotnet run --project services/hub/src/Aiva.Hub.Api }
    "agent" { Push-Location services/agent; try { uv run uvicorn aiva_agent.main:app --host 127.0.0.1 --port 5080 --reload } finally { Pop-Location } }
    "voice" { Push-Location services/voice; try { uv run uvicorn aiva_voice.main:app --host 127.0.0.1 --port 5090 --reload } finally { Pop-Location } }
    "desktop" { Push-Location apps/desktop; try { npm run tauri dev } finally { Pop-Location } }
}

