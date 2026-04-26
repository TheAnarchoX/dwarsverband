.PHONY: check-tools dev reset-local format test api web worker

check-tools:
	./scripts/check-tools.sh

dev:
	./scripts/dev.sh

reset-local:
	./scripts/reset-local.sh

format:
	./scripts/format.sh

test:
	./scripts/test.sh

api:
	cd services/api && dotnet run --project src/Dwarsverband.Api/Dwarsverband.Api.csproj

web:
	pnpm --filter @dwarsverband/web dev

worker:
	cd workers/ingestion && uv run dwarsverband-ingestion
