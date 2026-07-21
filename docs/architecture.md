# Architecture

The Hub owns durable state and policy. Clients never treat Agent, Voice, Hermes, LiveKit, or a model provider as authoritative. Adapters keep every external runtime replaceable.

## Text conversation

```mermaid
flowchart LR
  D[Desktop Svelte/Tauri] -->|HTTP localhost| H[ASP.NET Core Hub]
  H -->|persist| S[(SQLite)]
  H -->|adapter HTTP| A[FastAPI Agent]
  A --> M[Mock Hermes adapter]
  H -.->|future SignalR events| D
```

## Future voice

```mermaid
flowchart LR
  D[Desktop audio client] <-->|WebRTC| L[Self-hosted LiveKit]
  L <-->|room audio| V[Voice service]
  V --> STT[Replaceable STT]
  V --> TTS[Replaceable TTS]
  V <--> H[Hub]
  H <--> A[Agent]
```

## Future multi-device topology

```mermaid
flowchart TB
  Desktop[Desktop client] --> Hub[Authoritative Hub]
  Android[Android client] -->|authenticated encrypted link| Hub
  Future[Future client] -->|authenticated encrypted link| Hub
  Hub --> DB[(SQLite)]
  Hub --> Agent[Agent adapter]
  Hub --> Voice[Voice adapter]
```

## Memory lifecycle

```mermaid
flowchart LR
  C[Conversation message] --> E[Candidate extraction]
  E --> V[Validate / deduplicate]
  V --> X[Contradiction / supersession]
  X --> DB[(Hub memory records + provenance)]
  DB --> R[Retrieve and rank]
  R --> P[Compact context packet]
  P --> L[Hermes or local model]
```

Extraction, semantic retrieval, and contradiction handling are future work. Current explicit CRUD preserves the authoritative storage boundary.

## Reminder delivery

```mermaid
sequenceDiagram
  participant C as Client
  participant H as Hub scheduler
  participant DB as SQLite
  participant D as Device router
  C->>H: Create reminder with timezone
  H->>DB: Store UTC due time and policy
  H->>D: Trigger once when due
  D-->>C: Notification event
  C->>H: Acknowledge
  H->>DB: Record acknowledgement
  H-->>D: Clear on other devices
```

Scheduler execution and OS delivery are not implemented. The future design uses idempotent delivery keys, bounded retry with backoff, and policy-based escalation to another present device.

## Context modes

```mermaid
flowchart LR
  U[User selects Work or Home] --> H[Hub context state]
  H --> T[Allowed tool groups]
  H --> N[Notification policy]
  H --> P[Personality composition]
  H --> A[Account and privacy policy]
  T & N & P & A --> R[One Aiva identity, adapted response]
```

Work and home are the initial modes. Focus, sleep, and away can be added without creating separate identities.
