# Aiva Agent Instructions

Read `docs/PROJECT_SPEC.md` before making architectural changes.

## Project principles

- Aiva is local-first and desktop-first.
- The Hub is the source of truth for devices, memory, reminders, and state.
- Hermes is accessed through an adapter.
- LiveKit and model providers must remain replaceable.
- Use localhost-only networking by default.
- Do not commit secrets.
- Do not expose services publicly.
- Do not use `sudo`.
- Do not modify files outside the repository.
- Avoid premature abstraction.
- Keep every service independently runnable.
- Add tests for meaningful behaviour.
- Update documentation when architecture changes.

## Current stack

- Desktop: Tauri 2 + TypeScript
- Hub: ASP.NET Core + SQLite
- Agent: Python + FastAPI
- Voice: Python placeholder, later LiveKit
- Contracts: shared JSON schemas
