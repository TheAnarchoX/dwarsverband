import re


def normalise_entity_name(value: str) -> str:
    cleaned = re.sub(r"\s+", " ", value).strip()
    return cleaned


def stable_entity_key(value: str) -> str:
    return re.sub(r"[^a-z0-9]+", "-", normalise_entity_name(value).lower()).strip("-")
