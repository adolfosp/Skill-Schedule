# Skill Schedule documentation

Start here to get the full context of the project.

| Document | What it answers |
|---|---|
| [product/vision.md](product/vision.md) | What is the project, why it exists, and its guiding principles. |
| [product/domain-model.md](product/domain-model.md) | Entities, relations, enums and business rules. |
| [product/roadmap.md](product/roadmap.md) | What each version (V1, V2, V3 and beyond) delivers. |
| [product/brand.md](product/brand.md) | Logo files and brand colors. |
| [product/ui-reference.md](product/ui-reference.md) | How the images in `design/` map to screens and versions. |
| [product/lab-scenarios.md](product/lab-scenarios.md) | Where each lab technology (Redis, RabbitMQ, Kafka, ClickHouse, MongoDB, ...) is used and why. |
| [adr/](adr/README.md) | Architecture and product decisions, one short file each. |
| [database-migrations.md](database-migrations.md) | How to create and apply EF Core migrations (Portuguese). |

## How the work is tracked

The backlog lives in OpenProject (project "Skill"). The hierarchy is:

```text
Version (milestone) -> Epic (Summary task) -> Feature (Summary task) -> Task
```

- **V1** is split in versions `M0` to `M4`.
- **V2** and **V3** have one version each. Their Features are described, but tasks are only created when the version starts.
- **V4+** is an open backlog of ideas.

## Conventions

- Code and technical documentation are written in English (see `AGENTS.md`).
- Work items in OpenProject are written in Portuguese.
- Every API route change must update the `.http` file and the Postman collection.
