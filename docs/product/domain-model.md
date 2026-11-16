# Domain model (V1)

## Relations

```text
Technology --< StudyTopic >-- (optional) --+
    |                                      |
    +--< ProjectTechnology >-- Project ----+
                                  |
                                  +--< Task
```

- A technology has many study topics.
- A project uses many technologies (N:N through `ProjectTechnology`).
- A project has many tasks.
- A study topic may optionally point to a project.

## Entities

### Technology

A language, framework, tool or practice being studied.

| Field | Notes |
|---|---|
| `name` | Unique among active records. |
| `description` | |
| `category` | Language, Framework, Database, Messaging, Infrastructure, Tool, Practice, Other. |
| `icon` | Text: icon name or URL. No upload in V1. |
| `reference_links` | List of URLs. |
| `status` | NotStarted, Studying, Paused, Completed. |
| `level` | Beginner, Intermediate, Advanced. |
| `priority` | Low, Medium, High. |
| `start_date`, `created_at`, `updated_at`, `active` | |

Progress = completed topics / active topics. Without topics it is empty.

### Project

One entity for **projects, POCs and studies**. See [ADR-0001](../adr/0001-unified-project-entity.md).

| Field | Notes |
|---|---|
| `name` | Unique among active records. |
| `description` | |
| `type` | Project, POC, Study. |
| `status` | Idea, InProgress, Paused, Completed. "Overdue" is derived from the deadline. |
| `priority` | Low, Medium, High. |
| `initial_date`, `deadline` | `deadline` is optional. If present it must be after `initial_date`. |
| `minutes_by_week` | Planned weekly effort. |
| `tags` | List of text. |
| `created_at`, `updated_at`, `active` | |

Progress = done tasks / active tasks. Without tasks it is empty ("no measurable progress").

### ProjectTechnology

Join table with a composite key (`project_id`, `technology_id`). A project needs at least one technology.

### Task

| Field | Notes |
|---|---|
| `project_id` | Required. See [ADR-0002](../adr/0002-tasks-belong-to-project.md). |
| `title`, `description` | |
| `status` | Todo, InProgress, Done. |
| `priority` | Low, Medium, High. |
| `due_date`, `completed_at`, `order` | `completed_at` is set when the task becomes Done and cleared when reopened. |
| `created_at`, `updated_at`, `active` | |

### StudyTopic

| Field | Notes |
|---|---|
| `technology_id` | Required. |
| `project_id` | Optional link to a project. |
| `name`, `description` | |
| `status` | NotStarted, Studying, ToReview, Completed. |
| `priority`, `level` | Same enums as above. |
| `created_at`, `updated_at`, `active` | |

Topics have no tasks in V1.

## Business rules

- A technology can exist without topics or projects.
- A technology with active topics or projects cannot be deleted (409).
- A project cannot be created without at least one technology.
- A task cannot be created in an inactive project.
- Deleting is a soft delete (`active = false`) and can be undone. See [ADR-0004](../adr/0004-soft-delete.md).
- Progress is always calculated. See [ADR-0003](../adr/0003-calculated-progress.md).
- Enums are stored as text in the database.

## Changes needed in the current `Project`

The existing table differs from this model:

| Today | V1 target |
|---|---|
| `technologies` as `text[]` | `ProjectTechnology` rows. |
| `status` as `text[]` | A single status value. |
| `priority` as integer | Low, Medium, High (mapping proposal: 1 = High, 2 = Medium, 3+ = Low). |
| No `type` | `type` with default Project. |
| `deadline` required by validation | Optional. |
| Update and lookup by name | By id, so a project can be renamed. |

## Out of V1

`user_id` columns (added in V2), study sessions, events, goals, notes, resources, milestones and review dates. See [roadmap.md](roadmap.md).
