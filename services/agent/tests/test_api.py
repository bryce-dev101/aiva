from fastapi.testclient import TestClient

from aiva_agent.main import app

client = TestClient(app)


def test_health() -> None:
    response = client.get("/health")
    assert response.status_code == 200
    assert response.json()["status"] == "healthy"


def test_chat_uses_mock_adapter() -> None:
    response = client.post("/chat", json={"message": "hello", "context_mode": "work"})
    assert response.status_code == 200
    assert response.json()["provider"] == "mock-hermes"
    assert "hello" in response.json()["content"]


def test_rejects_blank_chat() -> None:
    assert client.post("/chat", json={"message": ""}).status_code == 422
