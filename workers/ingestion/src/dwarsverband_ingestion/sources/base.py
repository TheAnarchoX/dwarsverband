from abc import ABC, abstractmethod

from dwarsverband_ingestion.jobs.models import SourceFetchRecord


class SourceAdapter(ABC):
    name: str

    @abstractmethod
    async def fetch(self) -> list[SourceFetchRecord]:
        """Fetch public-source records with metadata required for reproducibility."""
