# Aiva

Aiva is a local-first, desktop-first personal assistant. This repository is a production-minded Phase 1 foundation: a Svelte/Tauri desktop client talks only to the authoritative ASP.NET Core Hub; the Hub persists state in SQLite and reaches replaceable Python Agent and Voice boundaries. All host services bind to localhost by default.

## What works

- Minimal chat UI with work/home context, connection state, transcript, animated talking circle, and graceful offline errors.
- Hub health/status, conversations, memory CRUD, emotion/relationship reads, device registration, reminder CRUD, context mode, OpenAPI, and SignalR boundary.
- Hub-to-Agent mocked chat with conversation persistence.
- Agent health, validated chat, mocked SSE streaming, and placeholder memory extraction.
- Voice health/status and provider protocols without audio or model dependencies.
- Shared JSON Schema, personality fragments, tests, scripts, and optional Compose services.

## Prerequisites

.NET 9 SDK, Python 3.12+ with `uv`, Node 20+ with npm, and—only for the native desktop shell—Rust stable plus the [Tauri 2 platform prerequisites](https://v2.tauri.app/start/prerequisites/). Docker is optional.

Install project-local dependencies:

```powershell
cd apps/desktop; npm install; cd ../..
cd services/agent; uv sync --group dev; cd ../..
cd services/voice; uv sync --group dev; cd ../..
dotnet restore services/hub/Aiva.Hub.sln
```

## Run

Use four terminals:

```powershell
./infrastructure/scripts/dev.ps1 agent
./infrastructure/scripts/dev.ps1 voice
./infrastructure/scripts/dev.ps1 hub
./infrastructure/scripts/dev.ps1 desktop
```

Without Rust, run the desktop frontend in a browser with `cd apps/desktop; npm run dev`. The default URLs are Hub `127.0.0.1:5070`, Agent `127.0.0.1:5080`, Voice `127.0.0.1:5090`, and Vite `127.0.0.1:1420`.

## Development

Run `build.ps1`, `test.ps1`, or `format.ps1` under `infrastructure/scripts` (matching `.sh` scripts are provided). Configuration precedence is environment variables, component configuration, then safe localhost defaults. Copy `.env.example` only as a reference; services do not automatically load it.

See [development](docs/development.md), [architecture](docs/architecture.md), [memory](docs/memory-design.md), [emotion](docs/emotion-design.md), [security](docs/security.md), and [roadmap](docs/roadmap.md).

## Repository layout

- `apps/desktop`, `apps/android` — current desktop and future mobile clients
- `services/hub`, `services/agent`, `services/voice` — independently runnable services
- `packages/contracts`, `packages/personality`, `packages/config` — shared assets
- `infrastructure` — optional Docker/LiveKit placeholders and workflows
- `data` — ignored local runtime state

## Deliberately deferred

Hermes installation, real LLMs, automatic memory extraction, embeddings/FTS, actual voice/LiveKit, authentication and pairing, OS notifications, recurring scheduler execution, SignalR client integration, Android, browser/search integrations, and remote exposure. Docker containers listen on their internal wildcard interfaces but publish exclusively to host loopback.
