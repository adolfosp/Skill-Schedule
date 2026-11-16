# ADR-0001: Projects, POCs and studies are one entity

Status: Accepted
Date: 2026-11-16

## Context

The original context described Project and POC as separate entities with similar fields (status, priority, technologies, tasks). The design also lists studies such as "MongoDB Studies" in the Projects screen.

## Decision

Use a single `Project` entity with a `type` field: `Project`, `POC` or `Study`.

## Consequences

- Tasks, progress, status and technologies are implemented once.
- The "convert a POC into a project" idea becomes changing `type`.
- The existing `Project` table is reused and reworked instead of creating a new table.
- Fields specific to a type (for example POC hypothesis and result) can be added later as optional fields.
