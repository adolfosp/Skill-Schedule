# ADR-0004: Soft delete with an `active` flag

Status: Accepted
Date: 2026-11-16

## Context

`Project` already uses `active` with a global query filter. Entities with links must not lose related data by accident.

## Decision

Every entity uses `active` for deletion. Delete sets `active = false`, and a reactivate operation sets it back. Unique indexes on names only apply to active records.

## Consequences

- Deleted records can be restored.
- Deleting a technology with active topics or projects is blocked (409).
- Queries must ignore the global filter when reactivating.
- Hard delete and data retention are not part of V1.
