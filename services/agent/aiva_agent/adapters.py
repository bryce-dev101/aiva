from typing import Protocol

from .contracts import ChatRequest


class HermesAdapter(Protocol):
    async def complete(self, request: ChatRequest) -> str: ...


class LanguageModelProvider(Protocol):
    async def generate(self, prompt: str) -> str: ...


class MemoryRetriever(Protocol):
    async def retrieve(self, query: str) -> list[dict[str, object]]: ...


class MemoryExtractor(Protocol):
    async def extract(self, text: str) -> list[dict[str, object]]: ...


class ToolRegistry(Protocol):
    def available_tools(self, permission_groups: set[str]) -> list[str]: ...


class PromptBuilder(Protocol):
    def build(self, request: ChatRequest) -> str: ...


class EmotionContextProvider(Protocol):
    async def get_context(self) -> dict[str, float]: ...


class PersonalityProvider(Protocol):
    async def get_context(self, mode: str) -> str: ...


class ConversationStore(Protocol):
    async def append(self, conversation_id: str, role: str, content: str) -> None: ...


class MockHermesAdapter:
    async def complete(self, request: ChatRequest) -> str:
        mode_note = "briefly" if request.context_mode == "work" else "warmly"
        return (
            f"I hear you. I’m responding {mode_note} from the local mock adapter: {request.message}"
        )
