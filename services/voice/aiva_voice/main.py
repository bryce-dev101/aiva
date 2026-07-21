from typing import Literal

from fastapi import FastAPI
from pydantic import BaseModel

app = FastAPI(title="Aiva Voice", version="0.1.0")


class VoiceStatus(BaseModel):
    state: Literal[
        "offline", "connecting", "idle", "listening", "thinking", "speaking", "interrupted", "error"
    ]
    provider: str
    livekit_connected: bool


@app.get("/health")
async def health() -> dict[str, str]:
    return {"status": "healthy", "service": "voice"}


@app.get("/status", response_model=VoiceStatus)
async def status() -> VoiceStatus:
    return VoiceStatus(state="idle", provider="mock", livekit_connected=False)
