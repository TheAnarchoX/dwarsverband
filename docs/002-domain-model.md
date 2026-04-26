# Domain Model

## Movements

`MovementOrganisation` represents activist organisations, NGOs, collectives, coalitions, unions, funds, training groups, legal support groups, media/research groups, and local chapters.

## Campaigns

`Campaign` stores campaign dossiers, demands, status, visibility, review status, and related `CampaignTimelineEntry` records for campaign memory.

## Resources

`Resource` and `ResourceVersion` model reusable guides, templates, playbooks, legal/protest explainers, Woo templates, press templates, accessibility checklists, legal observer guides, and facilitation formats.

## Intelligence

`PublicInterestEntity` represents public-interest entities such as organisations, companies, public bodies, institutions, lobby groups, public/professional person roles, campaigns, and contracts.

`EntityRelationship` links entities with a relationship type, confidence, review status, visibility, and optional source reference.

`Claim` records a factual statement separately from interpretation. Draft claims may have no evidence yet. Public or verified claims must have source-backed evidence.

`Evidence` links a claim to a `SourceReference`.

`SourceReference` stores URL where applicable, title, publisher, retrieval time, publication time when known, language, content hash placeholder, notes, and visibility.

## Research Desk

`ResearchRequest` stores structured questions, context, requested-by metadata, triage status, visibility, and review status.

## Ingestion

`IngestionJob` stores source type, target, JSON parameters, requester, status, timestamps, and result summary.

## Shared Governance Fields

Core records carry UUID primary keys, created/updated timestamps, review status, visibility level, and optimistic concurrency version fields.
