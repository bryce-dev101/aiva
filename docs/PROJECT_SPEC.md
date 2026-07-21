# Aiva Project Specification

## 1. Project Vision

Aiva is a fully local-first personal assistant and companion.

The long-term goal is to create one persistent Aiva that can be accessed from multiple devices, including a desktop application and an eventual Android application.

Aiva should ultimately support:

- Natural text and voice conversation
- Persistent and inspectable memory
- Emotional continuity
- Proactive reminders and scheduled actions
- Work and home context modes
- Web search and browser tools
- Device coordination
- Secure communication between devices
- Local model inference
- User-controlled permissions and privacy

This initial phase must **not** attempt to build the complete product.

The immediate goal is to create a clean, production-minded monorepo with minimal runnable foundations for the major components.

Prioritise a maintainable and runnable architecture over feature completeness.

---

## 2. Core Architectural Principles

- Aiva is local-first and desktop-first.
- Aiva should have one persistent identity across all devices.
- Desktop and Android applications are clients, not separate copies of Aiva.
- The Aiva Hub is the authoritative source of truth for devices, memory, reminders, context, and application state.
- Hermes should be integrated through an adapter rather than tightly coupled to the rest of the system.
- LiveKit and all model providers must remain replaceable.
- The real-time voice pipeline must remain separate from the main application backend.
- Memory must be inspectable, editable, attributable, and deletable.
- Emotional state must be structured and controlled rather than being left entirely to the language model.
- Localhost-only networking must be the default.
- Remote access must require authentication and encrypted transport.
- Tools that can affect the system, browser, files, accounts, or external services must be permission-gated.
- No component should silently expose services to the public internet.
- Avoid premature abstraction and unnecessary infrastructure.
- Keep every service independently runnable and testable.

---

## 3. Core Systems

### 3.1 Aiva Desktop

Technology:

- Tauri 2
- Rust desktop shell
- TypeScript frontend
- Prefer SvelteKit unless there is a strong technical reason to use React with Vite
- Desktop-first design

Responsibilities:

- Main user interface
- Text conversation
- Talking-circle interface
- Connection status
- Transcript display
- Work and home mode selection
- Memories interface
- Reminder management
- Device management
- Settings
- Local process supervision where appropriate
- Graceful offline behaviour

The first UI should remain minimal and functional. Do not add a full design system during the initial scaffold.

### 3.2 Aiva Hub

Technology:

- ASP.NET Core
- Latest stable .NET SDK already installed on the machine
- Entity Framework Core
- SQLite
- SignalR
- OpenAPI

Responsibilities:

- Device registration
- Device authentication foundations
- Client communication
- Conversation routing
- Scheduler and reminders
- Work and home context modes
- Notification routing
- Memory ownership and APIs
- Emotional-state ownership and APIs
- Relationship-state ownership
- Hermes integration
- Voice-service integration
- Presence tracking
- Service health
- Audit foundations
- Multi-device coordination

The Hub is the authoritative backend and source of truth.

### 3.3 Aiva Agent

Technology:

- Python 3.12 or newer when available
- FastAPI
- Uvicorn
- Pydantic
- Ruff
- Pytest
- Type hints
- Async APIs where appropriate
- `pyproject.toml`

Responsibilities:

- LLM orchestration
- Hermes Agent integration
- Prompt construction
- Tool use
- Memory retrieval
- Memory extraction
- Personality context
- Emotional context injection
- Streaming text generation
- Future LiveKit agent integration

Do not install, vendor, or fork Hermes during the initial scaffold.

Create a clear adapter boundary and a working mock implementation.

### 3.4 Aiva Voice

Technology:

- Python
- FastAPI
- Provider interfaces
- Future self-hosted LiveKit integration

Future responsibilities:

- Voice activity detection
- Speech-to-text
- Text-to-speech
- Turn detection
- Streaming audio
- Interruptions
- Audio-session management
- LiveKit integration

For the initial scaffold, only create:

- Service boundaries
- Configuration
- Health endpoint
- Status endpoint
- Provider interfaces
- Mock implementations where useful

Do not implement actual model inference yet.

### 3.5 Shared Contracts

Create shared schemas and contracts for communication between services and clients.

Include contracts for:

- Chat messages
- Streaming response events
- Conversation state
- Agent state
- Voice state
- Device registration
- Device presence
- Reminders
- Scheduled actions
- Memory records
- Memory sources
- Emotional state
- Emotional events
- Relationship state
- Context mode
- Notifications
- Service health
- Errors

Use JSON Schema or another practical cross-language contract format.

Do not introduce a heavy schema platform during the initial scaffold.

---

## 4. Target Repository Structure

Create a monorepo broadly following this structure:

```text
aiva/
├── apps/
│   ├── desktop/
│   │   ├── src/
│   │   ├── src-tauri/
│   │   └── README.md
│   │
│   └── android/
│       └── README.md
│
├── services/
│   ├── hub/
│   │   ├── src/
│   │   ├── tests/
│   │   └── README.md
│   │
│   ├── agent/
│   │   ├── aiva_agent/
│   │   ├── tests/
│   │   └── README.md
│   │
│   └── voice/
│       ├── aiva_voice/
│       ├── tests/
│       └── README.md
│
├── packages/
│   ├── contracts/
│   ├── personality/
│   └── config/
│
├── infrastructure/
│   ├── docker/
│   ├── livekit/
│   └── scripts/
│
├── data/
│   └── .gitkeep
│
├── docs/
│   ├── PROJECT_SPEC.md
│   ├── architecture.md
│   ├── development.md
│   ├── memory-design.md
│   ├── emotion-design.md
│   ├── security.md
│   └── roadmap.md
│
├── AGENTS.md
├── .env.example
├── .editorconfig
├── .gitignore
├── docker-compose.yml
├── README.md
└── LICENSE
```

Adjust exact folders where framework conventions require it, but preserve the architectural separation.

---

## 5. Aiva Hub Structure

Create an ASP.NET Core solution with pragmatic project separation:

```text
services/hub/
├── Aiva.Hub.sln
├── src/
│   ├── Aiva.Hub.Api/
│   ├── Aiva.Hub.Application/
│   ├── Aiva.Hub.Domain/
│   └── Aiva.Hub.Infrastructure/
└── tests/
    ├── Aiva.Hub.UnitTests/
    └── Aiva.Hub.IntegrationTests/
```

Use a pragmatic clean architecture.

Do not introduce excessive abstraction, complex mediator pipelines, or unnecessary domain patterns unless they solve an immediate problem.

### 5.1 Initial Domain Models

Create initial domain models for:

- Device
- DevicePresence
- Conversation
- ConversationMessage
- Reminder
- ScheduledAction
- Notification
- MemoryRecord
- MemorySource
- EmotionState
- EmotionEvent
- RelationshipState
- ContextMode

### 5.2 Hub Design Requirements

- SQLite is the initial database.
- Use Entity Framework Core.
- Include an initial migration when practical.
- Use UTC internally.
- Store timezone information where scheduling requires it.
- Use `Africa/Johannesburg` as the default development timezone.
- Use strongly typed IDs where they improve clarity, but avoid unnecessary complexity.
- Use dependency injection.
- Use structured logging.
- Include health endpoints.
- Include OpenAPI.
- Include SignalR for real-time client events.
- Support cancellation tokens.
- Add sensible validation and error handling.
- External systems must be accessed through replaceable adapters.
- Services must bind to localhost by default.
- Database paths must be configurable.

### 5.3 Hub Service Interfaces

Create interfaces for:

- Agent service
- Voice service
- Notification service
- Scheduler service
- Memory service
- Emotion service
- Relationship-state service
- Device service
- Presence service
- Context-mode service
- Authentication service
- Audit service

Use mock or local implementations where necessary.

### 5.4 Initial HTTP Endpoints

Create endpoints broadly resembling:

```text
GET    /health
GET    /api/status

POST   /api/chat
GET    /api/conversations
GET    /api/conversations/{id}
GET    /api/conversations/{id}/messages

GET    /api/memories
GET    /api/memories/{id}
POST   /api/memories
PUT    /api/memories/{id}
DELETE /api/memories/{id}

GET    /api/emotion
GET    /api/emotion/events

GET    /api/relationship

GET    /api/devices
POST   /api/devices/register
GET    /api/devices/{id}

GET    /api/reminders
POST   /api/reminders
PUT    /api/reminders/{id}
DELETE /api/reminders/{id}

GET    /api/context-mode
PUT    /api/context-mode
```

The chat endpoint may return a mocked response through the agent adapter.

Use consistent response and error shapes.

### 5.5 SignalR Events

Create a SignalR hub capable of sending events such as:

- `conversation.message.received`
- `conversation.message.delta`
- `conversation.completed`
- `agent.state.changed`
- `voice.state.changed`
- `reminder.triggered`
- `notification.created`
- `notification.acknowledged`
- `memory.created`
- `memory.updated`
- `memory.deleted`
- `emotion.changed`
- `relationship.changed`
- `device.presence.changed`
- `context.mode.changed`
- `service.health.changed`

Use strongly typed event payloads where practical.

---

## 6. Memory Design

Memory is one of Aiva’s core features and must remain transparent and controllable.

The system should eventually support:

- Stable user facts
- Episodic memories
- Raw conversation history
- Procedural knowledge
- Relationship memories
- Preferences
- Important people and entities
- Source provenance
- Confidence
- Importance
- Last confirmed time
- Contradictions
- Superseded memories
- User editing
- User deletion
- Search
- Semantic retrieval

### 6.1 Initial Memory Types

Support memory categories such as:

- `user_fact`
- `preference`
- `episode`
- `relationship`
- `procedural`
- `project`
- `person`
- `routine`
- `context`

### 6.2 Memory Record Shape

Each memory record should support fields resembling:

```json
{
  "id": "uuid",
  "type": "user_fact",
  "subject": "user",
  "key": "preferred_operating_system",
  "value": "CachyOS",
  "summary": "The user currently prefers CachyOS.",
  "confidence": 0.95,
  "importance": 0.65,
  "sourceConversationId": "uuid",
  "sourceMessageIds": ["uuid"],
  "createdAt": "UTC timestamp",
  "updatedAt": "UTC timestamp",
  "lastConfirmedAt": "UTC timestamp",
  "supersededById": null,
  "metadata": {}
}
```

### 6.3 Memory Rules

- Memory must be stored in SQLite initially.
- Do not add a separate vector database yet.
- Preserve the source conversation and source messages.
- Memories must support confidence values.
- Memories must support importance values.
- Memories must be editable.
- Memories must be deletable.
- Deleted memories must not continue appearing in generated context.
- Conflicting memories should be superseded rather than silently overwritten.
- The user must eventually be able to see why something was remembered.
- Automatic extraction must be added later, not required for the first scaffold.
- Create interfaces for future embedding and semantic-retrieval providers.
- Use SQLite FTS5 only if it can be added cleanly without fragile migrations.
- Otherwise document FTS5 as a later step.
- Hermes memory should not be the only authoritative copy of important user data.
- The Hub database remains the source of truth.

### 6.4 Future Memory Flow

The intended future flow is:

```text
Conversation message
        ↓
Candidate memory extraction
        ↓
Validation and duplicate detection
        ↓
Contradiction and supersession handling
        ↓
Authoritative storage in Aiva Hub
        ↓
Retrieval and ranking
        ↓
Compact context packet
        ↓
Hermes or local LLM
```

Do not inject entire conversation histories into every model request.

---

## 7. Emotional and Relationship State

Emotional state must be represented as structured backend data separate from the language model prompt.

The model may help interpret a conversation, but it must not have unrestricted authority to rewrite relationship state.

### 7.1 Immediate Emotional Values

Support values such as:

- Calmness
- Warmth
- Interest
- Joy
- Concern
- Playfulness
- Frustration
- Energy

### 7.2 Slow-Moving Relationship Values

Support values such as:

- Familiarity
- Trust
- Comfort
- Affection
- Shared history strength

### 7.3 Emotion Rules

- Values should remain between `0.0` and `1.0`.
- Immediate emotions may decay toward a defined baseline.
- Relationship values must change slowly.
- Every meaningful change should be stored as an event.
- Each event should include a reason and source.
- Emotion may influence tone and wording.
- Emotion must not override factual accuracy.
- Emotion must not override safety.
- Do not implement manipulative behaviour.
- Do not implement possessiveness.
- Do not reward user dependency.
- Do not create artificial emotional punishment.
- Do not allow one conversation to dramatically rewrite long-term relationship values.
- Provide deterministic or mocked updates during the first scaffold.
- Document the intended decay and update model.

### 7.4 Example Emotion Event

```json
{
  "id": "uuid",
  "emotion": "warmth",
  "previousValue": 0.61,
  "newValue": 0.64,
  "reason": "Positive collaborative conversation",
  "sourceConversationId": "uuid",
  "sourceMessageId": "uuid",
  "createdAt": "UTC timestamp"
}
```

---

## 8. Personality Package

Create:

```text
packages/personality/
├── identity.md
├── speaking-style.md
├── behaviour.md
├── boundaries.md
├── work-mode.md
├── home-mode.md
└── README.md
```

Use initial placeholder content describing Aiva as:

- Calm
- Warm
- Thoughtful
- Technically capable
- Gently playful
- Honest about uncertainty
- Respectful of privacy
- More concise during work mode
- More relaxed during home mode
- Never manipulative
- Never possessive
- Never claims to be human
- Never lets emotion override safety or factual accuracy

Do not write a highly romantic or overly immersive personality during the scaffold.

Keep personality files small, focused, and composable.

---

## 9. Work and Home Context Modes

Aiva should remain one identity while adapting to different contexts.

Do not build separate “Work Aiva” and “Home Aiva” identities.

Context modes should influence:

- Available tools
- Notification policy
- Tone
- Response length
- Account selection
- Privacy rules
- Which information may be spoken aloud
- Reminder urgency
- Whether proactive prompts are appropriate

Initial context modes:

- `work`
- `home`
- `focus`
- `sleep`
- `away`

The first scaffold only needs `work` and `home`, with a replaceable design for adding more modes later.

Example context state:

```json
{
  "mode": "work",
  "deviceId": "main-desktop",
  "timezone": "Africa/Johannesburg",
  "allowedToolGroups": [
    "work-calendar",
    "tasks",
    "developer-tools"
  ],
  "notificationPolicy": "focused",
  "updatedAt": "UTC timestamp"
}
```

---

## 10. Proactive Reminders and Scheduling

Active prompts are a core feature, not an optional extra.

Examples include:

- “Don’t forget your appointment.”
- “Time to wake up.”
- “Your meeting starts in fifteen minutes.”
- “You wanted to leave by six.”
- “Your download has finished.”
- “You have been working for several hours.”

### 10.1 Scheduling Rules

- Deterministic reminders must not depend on the LLM.
- Wake-up alarms must not require Hermes or model inference.
- Reminders should have stable IDs.
- Delivery state must be recorded.
- Acknowledgement on one device should clear or update the event on other devices.
- Use UTC internally.
- Store the intended timezone.
- Support one-time reminders.
- Prepare for recurring reminders.
- Prepare for conditional scheduled actions.
- Prevent duplicate delivery.
- Include a retry or escalation policy in the design documentation.
- Do not implement operating-system alarms during the initial scaffold.

### 10.2 Reminder Model

A reminder should support fields such as:

- ID
- Title
- Message
- Due time
- Timezone
- Recurrence
- Priority
- Delivery policy
- Preferred device
- Requires acknowledgement
- Created time
- Triggered time
- Acknowledged time
- Status
- Metadata

---

## 11. Device and Multi-Device Design

The long-term goal is one Aiva across desktop, Android, and future devices.

Each device should have its own identity and capabilities.

### 11.1 Device Model

A device should support:

- Device ID
- Friendly name
- Device type
- Platform
- Capabilities
- Trust status
- Pairing status
- Last seen
- Current presence
- Preferred notification priority
- Token metadata
- Revocation state

Example:

```json
{
  "deviceId": "bryce-phone",
  "deviceType": "android",
  "name": "Bryce's Phone",
  "capabilities": [
    "notifications",
    "microphone",
    "speaker"
  ],
  "trusted": true,
  "lastSeen": "UTC timestamp"
}
```

### 11.2 Presence States

Support states such as:

- Online
- Offline
- Active
- Idle
- Away
- DoNotDisturb
- Sleeping

### 11.3 Initial Scaffold Scope

For the first scaffold:

- Create the domain model.
- Create registration endpoints.
- Create presence contracts.
- Provide mocked presence behaviour.
- Do not implement remote pairing yet.
- Do not expose the Hub publicly.
- Create documentation for future device authentication.

---

## 12. Agent Service Requirements

Use a modern Python project structure.

Suggested layout:

```text
services/agent/
├── pyproject.toml
├── aiva_agent/
│   ├── __init__.py
│   ├── main.py
│   ├── api/
│   ├── adapters/
│   ├── contracts/
│   ├── services/
│   └── settings.py
├── tests/
└── README.md
```

### 12.1 Agent Endpoints

Expose:

```text
GET  /health
POST /chat
POST /chat/stream
POST /memory/extract
```

Streaming may be mocked using:

- Server-Sent Events, or
- Newline-delimited JSON

Choose one approach and document it.

### 12.2 Agent Interfaces

Create interfaces or protocols for:

- `HermesAdapter`
- `LanguageModelProvider`
- `MemoryRetriever`
- `MemoryExtractor`
- `ToolRegistry`
- `PromptBuilder`
- `EmotionContextProvider`
- `PersonalityProvider`
- `ConversationStore`

Create a `MockHermesAdapter` so the service runs without Hermes installed.

### 12.3 Agent Behaviour

For the scaffold:

- Health endpoint must work.
- Chat endpoint must accept a valid request.
- Chat endpoint must return a mocked Aiva response.
- Streaming endpoint must emit mocked incremental events.
- Validate request and response models.
- Include unit tests.
- Do not call external AI APIs.
- Do not install models.
- Do not require GPU support.
- Keep provider configuration replaceable.

---

## 13. Voice Service Requirements

Suggested layout:

```text
services/voice/
├── pyproject.toml
├── aiva_voice/
│   ├── __init__.py
│   ├── main.py
│   ├── api/
│   ├── adapters/
│   ├── providers/
│   ├── sessions/
│   └── settings.py
├── tests/
└── README.md
```

### 13.1 Voice Endpoints

Expose:

```text
GET /health
GET /status
```

### 13.2 Voice Interfaces

Define interfaces or protocols for:

- `SpeechToTextProvider`
- `TextToSpeechProvider`
- `VoiceActivityDetector`
- `TurnDetector`
- `VoiceSession`
- `LiveKitAdapter`
- `AudioDeviceProvider`

### 13.3 Voice States

Support contracts for:

- Offline
- Connecting
- Idle
- Listening
- Thinking
- Speaking
- Interrupted
- Error

Do not implement real microphone capture, LiveKit, STT, or TTS during the initial scaffold.

---

## 14. Desktop Requirements

Create a minimal Tauri desktop application.

### 14.1 Initial Pages

Include navigation for:

- Chat
- Memories
- Reminders
- Devices
- Settings

### 14.2 Chat Interface

Include:

- Central talking circle
- Current Aiva state
- Connection status
- Transcript area
- Text input
- Send button
- Work/Home mode selector
- Error state
- Offline state

### 14.3 Talking-Circle States

Support visual states:

- Offline
- Connecting
- Idle
- Listening
- Thinking
- Speaking
- Error

Use simple CSS animation.

Do not introduce canvas, WebGL, VRM, 3D rendering, or an avatar.

### 14.4 Hub Integration

- Connect to Hub health and status endpoints.
- Use a typed API client.
- Send text chat requests to the Hub.
- Display mocked chat responses.
- Prepare for SignalR integration.
- Do not crash when the Hub is unavailable.
- Show a helpful offline message.
- Keep API URLs configurable.

---

## 15. Android Application

Do not build the Android application during the first scaffold.

Create:

```text
apps/android/README.md
```

Document the intended Android responsibilities:

- Voice and text interaction
- Notifications
- Alarms
- Foreground voice service
- Device pairing
- Presence
- Conversation handoff
- LiveKit audio
- Quick actions
- Lock-screen controls
- Background restrictions
- Battery optimisation considerations

Leave open the implementation choice between:

- Tauri Mobile
- Native Kotlin with Jetpack Compose

Do not force code sharing before a notification and background-voice prototype has validated Tauri Mobile for the required behaviour.

---

## 16. Web Search and Tool Design

Aiva should eventually support both lightweight web search and full browser interaction.

Keep these as separate tool categories:

### Web Search

- Search-result retrieval
- Quick factual lookup
- Source metadata
- Citation support
- Lower overhead
- Read-only by default

### Browser Tool

- Interactive website navigation
- Authenticated sessions
- Forms
- Page interaction
- Higher risk
- Explicit permission required

The initial scaffold should only define tool interfaces and permissions.

Do not implement real browser automation or external search APIs.

---

## 17. Local Development

Create a root-level development workflow.

Include commands or scripts to:

- Start the Hub
- Start the Agent
- Start the Voice service
- Start the Tauri desktop application
- Run all tests
- Format all code
- Lint all code
- Build all components

Prefer a `justfile` if `just` is installed.

Otherwise, provide practical scripts for both Windows and Linux where possible.

Possible script locations:

```text
infrastructure/scripts/
├── dev.ps1
├── dev.sh
├── test.ps1
├── test.sh
├── format.ps1
└── format.sh
```

Local non-Docker development must remain supported.

Do not require Docker to run the project.

---

## 18. Docker and Local Infrastructure

Create a root `docker-compose.yml` for optional development infrastructure.

It may include placeholders for:

- Aiva Hub
- Aiva Agent
- Aiva Voice
- LiveKit Server

Do not containerise the Tauri desktop application.

Do not install LiveKit globally.

Create placeholder configuration under:

```text
infrastructure/livekit/
```

The initial Compose setup should be optional and should not prevent services from running directly on the host.

---

## 19. Configuration

Create a root `.env.example` with placeholders such as:

```env
AIVA_ENVIRONMENT=Development
AIVA_DATA_DIR=./data

AIVA_HUB_URL=http://127.0.0.1:5070
AIVA_AGENT_URL=http://127.0.0.1:5080
AIVA_VOICE_URL=http://127.0.0.1:5090

AIVA_DATABASE_PATH=./data/aiva.db

LIVEKIT_URL=ws://127.0.0.1:7880
LIVEKIT_API_KEY=devkey
LIVEKIT_API_SECRET=devsecret

LOCAL_LLM_BASE_URL=http://127.0.0.1:1234/v1
LOCAL_LLM_MODEL=

AIVA_TIMEZONE=Africa/Johannesburg
```

Rules:

- Do not commit real secrets.
- Do not generate production credentials.
- Default services to localhost.
- Keep all ports configurable.
- Use clearly named settings.
- Document configuration precedence.

---

## 20. Security Foundations

Document and scaffold for:

- Localhost-only services by default
- Authentication before remote-device access
- Device pairing
- Per-device tokens
- Token revocation
- Encrypted transport
- Permission-gated tools
- Audit logging for sensitive actions
- No public internet exposure by default
- No silent browser control
- No silent desktop control
- User-visible memory editing and deletion
- Account separation between work and personal contexts
- Safe storage of local secrets
- Minimal mobile data caching
- Secure remote connectivity through a private encrypted network or future relay

Do not implement a complete authentication system during the initial scaffold.

Create clear interfaces and documentation for future implementation.

---

## 21. Documentation Requirements

### 21.1 Root README

The root `README.md` should explain:

- The project vision
- The architecture
- The current scaffold status
- Prerequisites
- How to run each component
- How components communicate
- What is mocked
- What is intentionally deferred
- Repository layout
- Development commands
- Security defaults

### 21.2 Architecture Documentation

Create Mermaid diagrams in `docs/architecture.md` showing:

1. Desktop to Hub to Agent communication
2. Future LiveKit voice flow
3. Future multi-device architecture
4. Memory flow
5. Reminder and notification flow
6. Work and home context flow

### 21.3 Other Documentation

Create:

- `docs/development.md`
- `docs/memory-design.md`
- `docs/emotion-design.md`
- `docs/security.md`
- `docs/roadmap.md`

Documentation should describe intended behaviour honestly.

Do not claim unimplemented features are working.

---

## 22. Roadmap

Create a roadmap using these phases.

### Phase 1: Desktop Text Conversation

- Monorepo scaffold
- Tauri desktop
- Hub
- Agent adapter
- Mocked chat
- SQLite
- Service health
- Basic tests

### Phase 2: Persistent Memory

- Conversation storage
- User profile
- Explicit memory creation
- Memory editing
- Memory deletion
- Provenance
- Searchable history

### Phase 3: Local Voice

- Self-hosted LiveKit
- Local STT
- Local TTS
- VAD
- Turn detection
- Talking circle
- Streaming
- Interruption support

### Phase 4: Proactive Reminders

- One-time reminders
- Recurring routines
- Desktop notifications
- Calendar integration
- Morning briefings
- Notification policy
- Acknowledgement

### Phase 5: Android Client

- Device pairing
- Text chat
- Notifications
- Local alarms
- Voice
- Conversation handoff
- Presence

### Phase 6: Multi-Device Coordination

- Device registry
- Preferred device routing
- Presence-aware delivery
- Notification escalation
- Shared conversation state
- Remote connectivity

### Phase 7: Work and Home Intelligence

- Context modes
- Account separation
- Context-sensitive tools
- Quiet hours
- Privacy policies
- Location-aware behaviour where explicitly enabled
- Work and home notification rules

---

## 23. Quality Requirements

- Keep code readable.
- Avoid empty placeholder files with no useful content.
- Avoid premature abstractions.
- Avoid fake complexity.
- Add comments only when they explain important decisions.
- Use consistent naming.
- Ensure each runnable service starts successfully.
- Ensure health endpoints work.
- Ensure tests compile and run.
- Do not hide errors.
- Add sensible error handling.
- Use type checking where supported.
- Use formatting and linting tools.
- Keep dependencies minimal.
- Do not add a microservice message broker.
- Do not add Kubernetes.
- Do not add a separate vector database.
- Do not add cloud dependencies.
- Do not install large models.
- Do not install Hermes or LiveKit globally.
- Do not modify system-wide configuration.
- Do not use `sudo`.
- Do not make changes outside the project directory.
- Do not push or publish anything.
- Do not expose services publicly.
- Do not initialise Git if already inside a Git repository.

---

## 24. Execution Process for the Coding Agent

Before changing files:

1. Inspect the current directory.
2. Check whether the directory is already inside a Git repository.
3. Check installed versions of:
   - Git
   - Node.js
   - npm, pnpm, or Bun
   - Rust
   - Cargo
   - Tauri prerequisites
   - .NET SDK
   - Python
4. Use currently installed compatible versions where possible.
5. Report any missing required tools.
6. Do not use `sudo`.
7. Do not make changes outside the project directory.
8. Do not silently install system-wide dependencies.

Then:

1. Create the monorepo structure.
2. Scaffold the runnable projects.
3. Add contracts and initial models.
4. Add configuration.
5. Add tests.
6. Add documentation.
7. Run formatting.
8. Run linting.
9. Run builds.
10. Run tests.
11. Fix failures caused by the scaffold.
12. Leave unrelated environment problems clearly documented.

At completion, provide a summary containing:

- Files and projects created
- Architectural decisions made
- Commands used to run the project
- Builds that passed
- Tests that passed
- Linting and formatting results
- Missing dependencies
- Deferred work
- Assumptions made
- Any known limitations

Prioritise a clean, runnable foundation over implementing features.

---

## 25. Definition of Done for the Initial Scaffold

The initial scaffold is complete when:

- The repository structure exists.
- The Hub starts locally.
- The Agent starts locally.
- The Voice placeholder starts locally.
- The desktop application starts.
- The desktop can check Hub health.
- The desktop can submit a text message.
- The Hub can call the mocked Agent adapter.
- A mocked response appears in the desktop transcript.
- SQLite is configured for the Hub.
- Initial domain models exist.
- Health endpoints work.
- Basic unit tests pass.
- Documentation describes what works and what is deferred.
- No large models or global services have been installed.
- No services are exposed publicly by default.
