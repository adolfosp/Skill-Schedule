# ADR-0003: Progress is calculated, never typed by hand

Status: Accepted
Date: 2026-11-16

## Context

A manual progress field and a calculated one would create two sources of truth.

## Decision

- Project progress = done tasks / active tasks.
- Technology progress = completed topics / active topics.
- With no items, the progress is empty and the UI shows "no measurable progress" (not 0%).
- All tasks have the same weight.

## Consequences

- There is no `progress` column.
- The API returns `done`, `total` and `percent` (null when `total` is 0).
- Weights and milestones can be added later without changing this rule for V1.
