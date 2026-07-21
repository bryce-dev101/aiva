from typing import Literal
from uuid import UUID, uuid4

from pydantic import BaseModel, Field


class ChatRequest(BaseModel):
    message: str = Field(min_length=1, max_length=20_000)
    conversation_id: UUID | None = None
    context_mode: Literal["work", "home"] = "home"


class ChatResponse(BaseModel):
    conversation_id: UUID = Field(default_factory=uuid4)
    message_id: UUID = Field(default_factory=uuid4)
    content: str
    provider: str = "mock-hermes"


class MemoryExtractRequest(BaseModel):
    text: str = Field(min_length=1, max_length=50_000)


class MemoryExtractResponse(BaseModel):
    candidates: list[dict[str, object]] = []
