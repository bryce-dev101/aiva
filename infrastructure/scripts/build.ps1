$ErrorActionPreference = "Stop"
dotnet build services/hub/Aiva.Hub.sln --configuration Release
Push-Location apps/desktop
try { npm run build } finally { Pop-Location }
Push-Location services/agent
try { uv run --group dev python -m compileall -q aiva_agent } finally { Pop-Location }
Push-Location services/voice
try { uv run --group dev python -m compileall -q aiva_voice } finally { Pop-Location }
if (Get-Command cargo -ErrorAction SilentlyContinue) { Push-Location apps/desktop/src-tauri; try { cargo check } finally { Pop-Location } } else { Write-Warning "Rust/Cargo missing; native Tauri build skipped." }

