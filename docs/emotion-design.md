# Emotion and relationship state

The Hub owns immediate emotion and slow-moving relationship values separately from model output. All values are constrained conceptually to 0–1; SQLite checks immediate state ranges and future application services must validate both structures.

Immediate values decay gradually toward configurable baselines using elapsed UTC time. An initial deterministic model should cap a single update to a small delta and record an event with previous/new values, reason, source, and related conversation/message. Long-term relationship values should use much smaller capped deltas and require repeated evidence. A model may propose an event but cannot directly rewrite state.

The scaffold supplies safe baselines and event models but no updater or decay job. Emotion may alter tone, never facts, safety, permissions, or user control. Manipulation, possessiveness, dependency reinforcement, and emotional punishment are prohibited.

