# Vision

## What it is

Skill Schedule is a personal platform to organize study, technologies, projects and proofs of concept (POCs).
It is not only a task list or a study calendar: it connects theoretical knowledge with practical work and shows progress over time.

## Why it exists

- Many technologies are studied at the same time without central tracking.
- It is hard to organize what must be learned inside each technology.
- POCs are not managed in a structured way.
- Practical projects are not linked to the knowledge they use.
- There is no consolidated view of learning progress.

The system must answer easily:

- Which technologies am I studying?
- Which topics do I still need to learn?
- Which POCs and projects do I have?
- Which tasks are pending, and what is my next activity?
- How much have I advanced in a given technology?

## Two goals at the same time

1. **A useful product.** A tool the author uses every day to organize studies.
2. **A learning lab.** The project itself is the place to practice dozens of technologies and engineering practices (security, observability, messaging, real time, testing, delivery, and more).

## Guiding principles

1. **Intentional complexity.** The project is allowed to be ambitious, but every technology or practice must have a declared learning goal and a place in the system. See [ADR-0007](../adr/0007-learning-lab-principle.md).
2. **Vertical slices.** Deliver features end to end (database, API, screen) so each increment can be used and tested.
3. **Design as the north star, V1 as a slice.** The images in `design/` show the long-term product. Each version delivers a part of it. See [ADR-0008](../adr/0008-design-north-star.md).
4. **One source of truth.** Progress is calculated, never typed by hand. See [ADR-0003](../adr/0003-calculated-progress.md).
5. **Never ending backlog.** When a feature is finished, two new ideas are added to the open backlog (V4+).

## Current state

- **Back-end:** .NET 10, ASP.NET Core controllers, EF Core with PostgreSQL 16, FluentValidation, Scalar (OpenAPI).
- **Layers:** `Domain`, `Application`, `Contracts`, `Infra` and the API project, protected by architecture tests (NetArchTest).
- **Local environment:** Docker Compose and .NET Aspire.
- **Front-end:** Angular (decided, not created yet). See [ADR-0006](../adr/0006-angular-frontend.md).
- **Implemented so far:** only the `Project` entity (create, update by name, soft delete, get by name).
- **CI/CD:** none yet. It will use the author's Jenkins. See [ADR-0009](../adr/0009-jenkins-ci.md).
- **Authentication:** none.
