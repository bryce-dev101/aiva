from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    host: str = "127.0.0.1"
    port: int = 5080
    hermes_provider: str = "mock"

    model_config = SettingsConfigDict(env_prefix="AIVA_AGENT_")
