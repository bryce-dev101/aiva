# Security foundations

All direct host workflows bind to `127.0.0.1`. Compose publishes ports only on host loopback. Remote access is unsupported and must not be enabled merely by changing a bind address.

Before remote devices are supported, add authenticated pairing, per-device scoped tokens, rotation and revocation, encrypted transport, replay protection, rate limiting, and auditable trust decisions. Prefer a private encrypted network or a designed relay. Store local secrets in OS-backed secure storage; never commit them or place production credentials in `.env`.

Tools are separated by permission group and risk. Search should be read-only by default. Browser, filesystem, account, and desktop actions require explicit user-visible permission and audit records; silent control is forbidden. Work and personal accounts and data-disclosure policies must remain separable.

Memory must be inspectable, attributable, editable, and deletable. Mobile clients should cache the minimum needed data and respect platform secret storage and background limits. Phase 1 authentication and audit interfaces are boundaries only—not security implementations—so the Hub must remain local.
