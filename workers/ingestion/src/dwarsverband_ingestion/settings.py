from functools import cached_property

from pydantic import Field
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_file=".env", extra="ignore")

    rabbitmq_host: str = Field("localhost", validation_alias="RABBITMQ_HOST")
    rabbitmq_port: int = Field(5672, validation_alias="RABBITMQ_PORT")
    rabbitmq_username: str = Field("dwarsverband", validation_alias="RABBITMQ_USERNAME")
    rabbitmq_password: str = Field("dwarsverband", validation_alias="RABBITMQ_PASSWORD")
    rabbitmq_exchange: str = "dwarsverband.events"
    ingestion_queue: str = "dwarsverband.ingestion.jobs"
    producer_name: str = "dwarsverband.ingestion-worker"
    min_request_interval_seconds: float = 1.0

    @cached_property
    def rabbitmq_url(self) -> str:
        return (
            f"amqp://{self.rabbitmq_username}:{self.rabbitmq_password}"
            f"@{self.rabbitmq_host}:{self.rabbitmq_port}/"
        )
