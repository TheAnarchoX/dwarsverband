from __future__ import annotations

import asyncio
import hashlib
from datetime import UTC, datetime
from urllib.parse import urlparse

import httpx
from bs4 import BeautifulSoup
from tenacity import retry, stop_after_attempt, wait_exponential

from dwarsverband_ingestion.jobs.models import SourceFetchRecord
from dwarsverband_ingestion.sources.base import SourceAdapter


class UrlFetchSource(SourceAdapter):
    name = "url-fetch"

    def __init__(self, url: str, min_request_interval_seconds: float = 1.0) -> None:
        self.url = url
        self.min_request_interval_seconds = min_request_interval_seconds

    async def fetch(self) -> list[SourceFetchRecord]:
        await self._respect_rate_limit()
        await self._check_robots_placeholder()
        html = await self._fetch_html()
        soup = BeautifulSoup(html, "lxml")
        title = self._title(soup)
        publisher = self._publisher(soup)
        content_hash = hashlib.sha256(html.encode("utf-8")).hexdigest()

        language = "unknown"
        if soup.html:
            raw_language = soup.html.get("lang")
            language = raw_language if isinstance(raw_language, str) else "unknown"

        return [
            SourceFetchRecord(
                url=self.url,
                title=title,
                publisher=publisher,
                retrieved_at=datetime.now(UTC),
                language=language,
                content_hash=f"sha256:{content_hash}",
                content=soup.get_text(" ", strip=True),
            )
        ]

    async def _respect_rate_limit(self) -> None:
        await asyncio.sleep(max(0.0, self.min_request_interval_seconds))

    async def _check_robots_placeholder(self) -> None:
        # TODO: add per-source robots.txt and terms-of-use checks before enabling broader fetching.
        return None

    @retry(wait=wait_exponential(multiplier=1, min=1, max=8), stop=stop_after_attempt(3))
    async def _fetch_html(self) -> str:
        async with httpx.AsyncClient(timeout=20.0, follow_redirects=True) as client:
            response = await client.get(self.url, headers={"User-Agent": "DwarsverbandIngestion/0.1"})
            response.raise_for_status()
            return response.text

    def _title(self, soup: BeautifulSoup) -> str:
        if soup.title and soup.title.string:
            return soup.title.string.strip()
        return self.url

    def _publisher(self, soup: BeautifulSoup) -> str:
        meta = soup.find("meta", attrs={"property": "og:site_name"})
        if meta and meta.get("content"):
            return str(meta["content"]).strip()
        return urlparse(self.url).netloc
