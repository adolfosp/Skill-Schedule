# Architecture decision records

Short records of decisions that shape the project. Each file has the context, the decision and its consequences.

| ADR | Decision |
|---|---|
| [0001](0001-unified-project-entity.md) | Projects, POCs and studies are one entity. |
| [0002](0002-tasks-belong-to-project.md) | Every task belongs to exactly one project. |
| [0003](0003-calculated-progress.md) | Progress is calculated, never typed by hand. |
| [0004](0004-soft-delete.md) | Soft delete with an `active` flag, and reactivation. |
| [0005](0005-no-auth-in-v1.md) | No login and no `user_id` in V1; both arrive in V2. |
| [0006](0006-angular-frontend.md) | Angular is the front-end. |
| [0007](0007-learning-lab-principle.md) | The project is a learning lab: complexity must be intentional. |
| [0008](0008-design-north-star.md) | The design is the north star; V1 is a vertical slice. |
| [0009](0009-jenkins-ci.md) | CI and CD run on the author's Jenkins, not on GitHub Actions. |

## Template

```markdown
# ADR-NNNN: Title

Status: Accepted | Superseded by ADR-XXXX
Date: YYYY-MM-DD

## Context
## Decision
## Consequences
```
