# Roadmap

Each version has a goal, a usable delivery, an exit criterion and what is left out.
The detailed work items are in OpenProject (project "Skill").

```text
V1  Core product        -> M0 Foundation, M1 Technologies, M2 Projects and Tasks, M3 Topics, M4 Dashboard
V2  Platform and Lab    -> identity, observability, architecture, data, delivery, advanced front-end
V3  Planning and Focus  -> planning, agenda, focus sessions, active learning
V4+ Continuous lab      -> open backlog of ideas
```

---

## V1 - Core product

**Goal:** organize studies and projects end to end, with a lean model.

**Delivery:** register technologies, projects (including POCs and studies), tasks and topics, and see progress on a simple dashboard.

| Milestone | Delivery |
|---|---|
| **M0 Foundation** | Project API fixed (rename, list, pagination, errors), CI, unit tests, Angular app with base layout. |
| **M1 Technologies** | Create, list, filter and detail technologies, end to end. |
| **M2 Projects and Tasks** | Project reworked to the new model, with technologies, tasks and calculated progress. |
| **M3 Topics** | Study topics per technology and real technology progress. |
| **M4 Dashboard** | Indicators, active projects, technologies in study, next task. |

**Exit criterion:** the reference journey runs without errors.

1. Create the technology RabbitMQ and its topics (exchanges, queues, dead letter exchange).
2. Create the POC or project "Messaging Lab" using .NET, RabbitMQ and Docker.
3. Create its tasks and complete some of them.
4. See progress and the next task on the dashboard.

**Not in V1:** login, planning, agenda, focus timer, notes, resources, review dates, Kanban.

---

## V2 - Platform and Lab

**Goal:** turn the working product into a platform where engineering practices are studied on real code.

**Delivery:** a secure, observable, tested and deployable system.

| Epic | Practices and technologies |
|---|---|
| **E5 Identity and security** | OIDC/JWT with Keycloak, multi-user (`user_id`), rate limiting, secrets. |
| **E6 Observability** | OpenTelemetry, Prometheus, Grafana, Serilog and Seq, health checks and alerts. |
| **E7 Architecture and quality** | CQRS with MediatR, API versioning, Testcontainers, Pact, mutation testing, Playwright, static analysis. |
| **E8 Data and performance** | Redis cache, query tuning, pagination strategies (offset vs cursor), optimistic concurrency, PostgreSQL full-text search. |
| **E9 Delivery and infrastructure** | Multi-stage Docker images, CD with Jenkins, Kubernetes with Helm. |
| **E10 Advanced front-end** | Angular signals, NgRx, Storybook, accessibility and i18n, PWA. |
| **E17 Alerts and real time** | Hangfire and Quartz, RabbitMQ with outbox, SignalR with Redis backplane, MongoDB notes and blockers, native WebSocket and SSE. |
| **E16 Events and analytics** | Kafka domain events, ClickHouse analytics, alerts, load generator, end-to-end flow. |

E16 and E17 were moved to V2 on purpose: they use data V1 already has (tasks, deadlines, projects), so the lab technologies are practiced early. V3 reuses them for agenda and focus sessions.

**Exit criterion:** every user sees only their own data, a request can be followed from the browser to the database in a trace, a completed task flows through RabbitMQ, Kafka, ClickHouse, Redis and SignalR without losing events, and the whole system installs with one command.

**Rules for V2:**
- Right after V1, the board starts with the lab technologies (observability first, then Redis, scheduling, RabbitMQ, SignalR, MongoDB, Kafka and ClickHouse), then the rest.
- Epics are independent and can be done in any order, except the dependencies marked in OpenProject (for example, E5.1 before E5.2).
- Every Feature has a learning goal, a place of application and a "done when" line.
- Tasks are created when the Feature is started.

---

## V3 - Planning and Focus

**Goal:** build the screens of the design that go beyond organizing: planning, agenda and focus.

**Delivery:** plan the week, schedule and remind, run focus sessions and review what was learned.

| Epic | Screen or capability | Practices and technologies |
|---|---|---|
| **E11 Weekly planning** | Planning screen | Goals, study blocks, hours distribution, drag and drop. |
| **E12 Agenda and reminders** | Agenda screen | Events and recurrence, deadlines, and reminders for events and reviews (reusing the V2 jobs and queues). |
| **E13 Focus and sessions** | Focus screen | Pomodoro state machine, real-time timer (reusing SignalR), session notes (reusing MongoDB), time insights (reusing ClickHouse). |
| **E14 Active learning** | Review, resources, history | Spaced repetition (SM-2), object storage (MinIO), event log. |

See [lab-scenarios.md](lab-scenarios.md) for where each technology is used and why.

**Exit criterion:** a full week can be planned, executed with focus sessions, and reviewed with the time spent per project and topic.

**Depends on:** V2 identity (E5.2) before planning, and the V2 lab epics (E16 and E17) for reminders, timer and insights.

---

## V4+ - Continuous lab

**Databases in depth (Epic E18).** Advanced indexes, replication and read replicas, partitioning, sharding, high availability with connection pooling, backup and zero-downtime migrations for PostgreSQL. Then replica sets and shards for MongoDB, shards and replicas for ClickHouse, Sentinel and Cluster for Redis, multiple brokers for Kafka and quorum queues for RabbitMQ. Each item is measured before and after with the load generator (E16.4).

**Distributed systems (OpenProject epic #840).** The case that ties the lab together: consistency and clocks, 2PC and TCC versus Saga, orchestrated Saga and workflow engines (Temporal, Cadence, Zeebe, Conductor, Kestra), resilience (retry, circuit breaker, bulkhead), idempotency and delivery guarantees, Kafka delivery semantics, locks and leader election, distributed cache, consistent hashing, CDC and versioned event contracts, CQRS read models, service decomposition and service mesh, offline sync with CRDTs, multi-region and disaster recovery, chaos engineering and SLOs. It closes with a mini distributed key-value store and a failure journey of the whole system split into services.

**Open backlog (Epic E15).** Examples: a service in Rust, stream processing (Kafka Streams or ksqlDB), event sourcing, GraphQL, gRPC, API gateway (APISIX), Terraform, GitHub integration, AI recommendations with the Claude API, semantic search with pgvector, gamification, certifications, a mobile app, full multi-tenancy.

**Rules:**
- Pull a Feature into a version only when it is going to be done, and then split it into tasks.
- When a Feature is finished, add two new ideas. The backlog never becomes empty.
- Register each studied technology in Skill Schedule itself (as a Technology, topics and a POC).
