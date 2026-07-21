# Memory design

SQLite in the Hub is authoritative. A memory includes category, subject/key/value, summary, confidence, importance, timestamps, source conversation/message IDs, supersession, and metadata. Explicit CRUD exists; active retrieval excludes superseded records. Deletion is physical in Phase 1, so deleted memory cannot be injected into context.

The intended pipeline is candidate extraction, validation and duplicate detection, contradiction/supersession, authoritative storage, retrieval/ranking, then a compact context packet. Entire histories must not be placed into every prompt. `IEmbeddingProvider` and `ISemanticMemoryRetriever` mark replaceable boundaries, but no embeddings, vector database, or automatic extraction is active. SQLite FTS5 is deferred until migrations and query behavior can be made robust.

Future work must add audit history for edits/deletes, visible provenance, transactional supersession, schema validation, access policy by context, and tests proving deleted or superseded records never reach prompts.

