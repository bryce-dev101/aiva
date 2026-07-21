from fastapi.testclient import TestClient

from aiva_voice.main import app

client = TestClient(app)


def test_health() -> None:
    assert client.get("/health").json()["status"] == "healthy"


def test_mock_status() -> None:
    response = client.get("/status")
    assert response.status_code == 200
    assert response.json() == {"state": "idle", "provider": "mock", "livekit_connected": False}
