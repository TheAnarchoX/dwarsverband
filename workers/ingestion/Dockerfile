FROM python:3.14-slim
WORKDIR /app

RUN pip install --no-cache-dir uv

COPY pyproject.toml uv.lock ./
COPY src src
RUN uv sync --frozen --no-dev

CMD ["uv", "run", "--no-sync", "dwarsverband-ingestion"]
