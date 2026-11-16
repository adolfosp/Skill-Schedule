# ADR-0007: The project is a learning lab

Status: Accepted
Date: 2026-11-16

## Context

The original context said to avoid overengineering. The author also wants the project to be ambitious, to practice dozens of technologies and engineering practices.

## Decision

Complexity is allowed when it is **intentional**. Every technology or practice enters the backlog with:

1. what will be learned,
2. where it is applied in the system,
3. a "done when" criterion.

Use a short ADR when a decision changes the architecture.

## Consequences

- Microservices, messaging and similar topics are not forbidden. They need a goal and a place in the system.
- The product core (V1) stays small so there is always something real to evolve.
- The backlog is open (V4+). When a Feature is finished, two new ideas are added.
- Each studied technology is also registered inside Skill Schedule.
