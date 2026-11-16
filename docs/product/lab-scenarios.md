# Lab scenarios

Skill Schedule is also a lab ([ADR-0007](../adr/0007-learning-lab-principle.md)).
Some technologies below are more than a study tracker needs. That is intentional: each one has a real situation inside the system, so it is learned by use.

The pain behind the project is the **lack of control** over studies, projects and deadlines. The scenarios below turn that into data and alerts.

## Technology to scenario

| Technology | Scenarios | Feature |
|---|---|---|
| **Redis** | Cache for the dashboard and lists. SignalR backplane. Shared rate limit counter. Lock so two instances do not send the same reminder. | E8.1, E13.2, E5.3, E12.3 |
| **RabbitMQ** | Reminder queue with retry and dead letter queue. "Snooze 10 minutes" with delayed messages. Fanout when a task is completed (cache invalidation and notification). | E12.4 |
| **Kafka** | Domain events as immutable facts (TaskCompleted, TopicStatusChanged, ...). Replay to rebuild metrics. Consumer groups. | E16.1 |
| **ClickHouse** | Tasks completed per day and technology, heatmap, streaks, velocity. In V3, time spent and planned vs spent. | E16.2, E16.4 |
| **MongoDB** | Notes on tasks and projects, blockers, text search, change stream to the screen. In V3, session notes, saved link previews and history. | E13.4, E14.2, E14.3 |
| **Scheduling** | 48 h before a deadline, task due today, weekly summary, stalled project alert. Hangfire first, then Quartz to compare. | E12.3, E16.3 |
| **WebSocket** | SignalR for live notifications and progress across tabs. In V3, the focus timer. Native WebSocket and SSE as a comparison. | E13.2, E13.5 |
| **Database depth** | Indexes, replication, partitioning, sharding, high availability, backup, and clusters for each store. | E18 (V4+) |

Features keep their original codes in OpenProject (for example E12.3), but live under the V2 epic E17.

## RabbitMQ and Kafka, each with its own role

They look similar but are used for different things here:

- **RabbitMQ** carries **commands and tasks** that must be done once: "deliver this reminder", "retry later".
- **Kafka** carries **facts that happened**, kept for replay: "this task was completed". Many consumers can read the same fact at different times.

## Reference flow: a task is completed

In V3, finished focus sessions feed the same flow.

```text
API --> PostgreSQL (task) + outbox, in one transaction
          |
          v
      publisher
       |        \
       v         v
   RabbitMQ     Kafka
       |           |
  reminder      consumer
   worker          |
    |   \          v
    |    \     ClickHouse --> Insights screen (cached in Redis)
    |     \
    v      v
 SignalR   Redis cache invalidation

Task note --> MongoDB
```

Epic E16 proves this flow with failures: stop each component, one at a time, and check that nothing is lost or duplicated.

## Rules for adding a scenario

1. Name the situation in the system, not only the technology.
2. Write what is learned and when it is "done".
3. If two technologies solve the same problem, implement both and record the comparison in an ADR.
