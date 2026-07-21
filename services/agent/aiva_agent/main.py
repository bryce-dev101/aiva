import asyncio
import json

from fastapi import FastAPI
from fastapi.responses import StreamingResponse

from .adapters import MockHermesAdapter
from .contracts import ChatRequest, ChatResponse, MemoryExtractRequest, MemoryExtractResponse

app = FastAPI(title="Aiva Agent", version="0.1.0")
adapter = MockHermesAdapter()


@app.get("/health")
async def health() -> dict[str, str]:
    return {"status": "healthy", "service": "agent", "provider": "mock-hermes"}


@app.post("/chat", response_model=ChatResponse)
async def chat(request: ChatRequest) -> ChatResponse:
    return (
        ChatResponse(
            conversation_id=request.conversation_id,
            content=await adapter.complete(request),
        )
        if request.conversation_id
        else ChatResponse(content=await adapter.complete(request))
    )


@app.post("/chat/stream")
async def chat_stream(request: ChatRequest) -> StreamingResponse:
    async def events():
        response = await adapter.complete(request)
        for token in response.split():
            yield f"data: {json.dumps({'type': 'delta', 'content': token + ' '})}\n\n"
            await asyncio.sleep(0)
        yield f"data: {json.dumps({'type': 'completed'})}\n\n"

    return StreamingResponse(events(), media_type="text/event-stream")


@app.post("/memory/extract", response_model=MemoryExtractResponse)
async def extract_memory(_: MemoryExtractRequest) -> MemoryExtractResponse:
    return MemoryExtractResponse(candidates=[])
