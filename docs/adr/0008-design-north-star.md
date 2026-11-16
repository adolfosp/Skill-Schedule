# ADR-0008: The design is the north star; V1 is a vertical slice

Status: Accepted
Date: 2026-11-16

## Context

The images in `design/` show Planning, Agenda and Focus screens, topic review dates, saved resources and history. The original context said these features were "for later".

## Decision

Treat the design as the long-term target. Each version delivers a slice of it:

- V1: Dashboard (simple), Projects, Technologies, topics and tasks.
- V3: Planning, Agenda, Focus, review and resources.

## Consequences

- The screens are not discarded, but they do not block V1.
- The model leaves room for them (for example `minutes_by_week` already exists in `Project`).
- `docs/product/ui-reference.md` lists the differences between the design and each version.
