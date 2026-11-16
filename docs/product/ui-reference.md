# UI reference

The images in `design/` are the visual reference. They show the long-term product, not only V1. See [ADR-0008](../adr/0008-design-north-star.md).

| Screen in `design/` | Content | Version |
|---|---|---|
| Dashboard | Indicator cards, my projects, weekly plan, today's focus, technologies in study. | V1 (simple version without weekly plan and focus). |
| Projects | Cards with progress, filters, status summary, project details. | V1 (milestones are not included). |
| Technology details (`design/tecnologia/`) | Tabs: Overview, Study topics, POCs, Saved resources, History. | V1: Overview, Topics, Projects. V3: Saved resources, History. |
| Planning | Weekly calendar, weekly goal, hours distribution. | V3 (E11). |
| Agenda | Month, week and list views, events, reminders, deadlines. | V3 (E12). |
| Focus | Pomodoro timer, session checklist, blockers, quick notes, session history. | V3 (E13). |

## Where the design differs from V1

- The design shows the user (avatar, name) and notifications. V1 has no login.
- Topics show review dates and time spent. Those arrive in V3.
- Projects show "milestones". V1 has no milestones; progress comes only from tasks.
- "Studies" such as "MongoDB Studies" appear as projects. In the model they are projects with `type = Study`.
- Each project card shows one technology. The model allows several.
- Priority is shown as High, Medium and Low, matching the enum.
