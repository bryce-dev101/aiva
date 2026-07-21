from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    host: str = "127.0.0.1"
    port: int = 5090
    provider: str = "mock"

    model_config = SettingsConfigDict(env_prefix="AIVA_VOICE_")
