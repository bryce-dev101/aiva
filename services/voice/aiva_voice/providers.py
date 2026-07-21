from collections.abc import AsyncIterator
from typing import Protocol


class SpeechToTextProvider(Protocol):
    async def transcribe(self, audio: bytes) -> str: ...


class TextToSpeechProvider(Protocol):
    def synthesize(self, text: str) -> AsyncIterator[bytes]: ...


class VoiceActivityDetector(Protocol):
    def contains_speech(self, audio: bytes) -> bool: ...


class TurnDetector(Protocol):
    def is_turn_complete(self, audio: bytes) -> bool: ...


class VoiceSession(Protocol):
    async def stop(self) -> None: ...


class LiveKitAdapter(Protocol):
    async def connect(self, room: str) -> VoiceSession: ...


class AudioDeviceProvider(Protocol):
    def list_devices(self) -> list[str]: ...
