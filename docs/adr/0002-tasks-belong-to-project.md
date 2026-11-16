# ADR-0002: Every task belongs to exactly one project

Status: Accepted
Date: 2026-11-16

## Context

The original context asked for tasks in a separate table, linked to projects, topics and POCs, but did not say how. A polymorphic link (`context_type` + `context_id`) loses referential integrity.

## Decision

`Task.project_id` is a required foreign key. Because POCs and studies are projects (ADR-0001), no polymorphism is needed. Study topics have no tasks in V1.

## Consequences

- The database guarantees the link.
- A topic that needs work is represented by a project of type `Study` linked to the topic.
- If topics need their own tasks later, add a nullable `topic_id` with a rule that exactly one context is set.
