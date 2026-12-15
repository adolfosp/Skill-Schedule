<a id="readme-top"></a>

<div align="center">
  <img src="assets/branding/logo-banner.png" width="520" alt="Skill Schedule logo: an S made of two connected nodes, in amber and orange, next to the project name">

  # Skill Schedule

  **A personal platform to organize studies, technologies, projects and POCs, and a lab to practice engineering.**

  ![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
  ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
  ![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)
  ![License](https://img.shields.io/badge/License-Apache%202.0-blue?style=for-the-badge)

  [About](#about-the-project) · [Features](#features) · [Technologies](#technologies) · [Installation](#installation) · [Local usage](#local-usage) · [Documentation](#documentation) · [Contributing](#contributing)
</div>

---

## About the project

<table>
  <tr>
    <td>
      <strong>Skill Schedule</strong> connects theoretical study with practical work. It tracks the technologies you study, the projects and proofs of concept (POCs) that use them, and the progress over time. It is also a learning lab: every technology and practice added to the project has a declared learning goal. The long-term goal is a full case study of <strong>distributed systems</strong>: messaging, event streaming, sagas, resilience, consensus, sharding, observability and chaos testing, all applied to real code.<br><br>
      The back end is a .NET 10 API with ASP.NET Core controllers, EF Core on PostgreSQL and FluentValidation. Layers are separated (Domain, Application, Contracts, Infra, API) and protected by architecture tests. An Angular front end is planned (see <a href="docs/adr/0006-angular-frontend.md">ADR 0006</a>).
    </td>
  </tr>
</table>

## Features

Delivered by the current API:

<table>
  <tr>
    <td width="50%"><strong>Project management</strong><br>Create, update, find by name and delete projects.</td>
    <td width="50%"><strong>Pagination</strong><br>List projects with <code>pageNumber</code> and <code>pageSize</code> on <code>GET /Project/paged</code>.</td>
  </tr>
  <tr>
    <td width="50%"><strong>Soft delete and audit</strong><br>Deleted projects are deactivated, not removed (<a href="docs/adr/0004-soft-delete.md">ADR 0004</a>).</td>
    <td width="50%"><strong>Health checks</strong><br><code>/health</code> and <code>/alive</code> endpoints from the shared service defaults.</td>
  </tr>
  <tr>
    <td width="50%"><strong>API reference</strong><br>OpenAPI document and Scalar UI at <code>/docs</code> in Development.</td>
    <td width="50%"><strong>Architecture tests</strong><br>NetArchTest rules keep the layer boundaries from being broken.</td>
  </tr>
</table>

Technologies, tasks, topics and a progress dashboard are planned for V1. See the [roadmap](docs/product/roadmap.md).

## Technologies

![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat-square&logo=docker&logoColor=white)
![Jenkins](https://img.shields.io/badge/Jenkins-D24939?style=flat-square&logo=jenkins&logoColor=white)

- **API:** ASP.NET Core controllers, FluentValidation, Scalar (OpenAPI).
- **Data:** PostgreSQL through EF Core and Npgsql, with migrations in `Skill-Schedule-API.Infra`.
- **Local orchestration:** .NET Aspire AppHost, or Docker Compose.
- **Tests:** MSTest and NetArchTest.
- **Delivery:** Jenkins pipeline (restore, build, test, vulnerable packages). See [ADR 0009](docs/adr/0009-jenkins-ci.md).

## Installation

### Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) with Compose

### Prepare the project

```bash
git clone https://github.com/adolfosp/Skill-Schedule.git
cd Skill-Schedule
dotnet restore ./Skill-Schedule-API/SkillScheduleAPI.slnx
```

### Environment variables

Copy the example file used by Docker Compose:

```powershell
Copy-Item .\Skill-Schedule-API\.env.example .\Skill-Schedule-API\.env
```

```env
POSTGRES_DB=skillschedule
POSTGRES_USER=skillschedule
POSTGRES_PASSWORD=skillschedule-local-only
POSTGRES_PORT=5432
API_HTTP_PORT=8080
```

| Variable | Description | Default |
|---|---|---|
| `POSTGRES_DB` | Database name. | `skillschedule` |
| `POSTGRES_USER` | Database user. | `skillschedule` |
| `POSTGRES_PASSWORD` | Database password (local use only). | `skillschedule-local-only` |
| `POSTGRES_PORT` | Host port for PostgreSQL. | `5432` |
| `API_HTTP_PORT` | Host port for the API container. | `8080` |

> The `.env` file is not versioned. Never commit real secrets to the repository.

## Local usage

Run everything with Docker Compose (the API applies pending migrations on start):

```powershell
docker compose --env-file .\Skill-Schedule-API\.env -f .\Skill-Schedule-API\docker-compose.yml up --build
```

The API answers at `http://localhost:8080`.

Other ways to run it (the `http` profile with only the database in Docker, and Aspire) are described in [docs/database-migrations.md](docs/database-migrations.md) (in Portuguese). With the `http` profile the API listens on `http://localhost:5228`. Try the routes with [`SkillScheduleAPI.http`](Skill-Schedule-API/Skill-Schedule-API/SkillScheduleAPI.http) or the [Postman collection](docs/SkillScheduleAPI.postman_collection.json).

### Quality

```powershell
dotnet build .\Skill-Schedule-API\SkillScheduleAPI.slnx
dotnet test .\Skill-Schedule-API\SkillScheduleAPI.slnx
```

## Project structure

```text
Skill-Schedule-API/                # solution, Aspire AppHost, ServiceDefaults, Docker Compose
├── Skill-Schedule-API/            # ASP.NET Core API (controllers, Program.cs, .http file)
├── Skill-Schedule-API.AppHost/    # Aspire host (PostgreSQL, PgWeb, API)
└── Skill-Schedule-API.ServiceDefaults/  # health checks and shared defaults
Skill-Schedule-API.Application/    # use cases, validations and DI
Skill-Schedule-API.Contracts/      # DTOs and pagination contracts
Skill-Schedule-API.Domain/         # entities and business rules
Skill-Schedule-API.Infra/          # DatabaseContext, EF Core migrations, persistence
Skill-Schedule-API.Infra.Tests/    # architecture tests
SkillScheduleAPI.Contract.Tests/   # contract tests
design/                            # visual reference images
docs/                              # product docs, ADRs, Postman collection
Jenkinsfile                        # CI pipeline
```

## API endpoints

Base route: `/Project`.

| Method | Route | Description |
|---|---|---|
| `POST` | `/Project` | Create a project. |
| `PATCH` | `/Project` | Update a project. |
| `GET` | `/Project/{name}` | Get a project by name. |
| `GET` | `/Project/paged` | List projects (`pageNumber`, `pageSize`). |
| `DELETE` | `/Project/{id}` | Delete a project. |
| `GET` | `/health`, `/alive` | Health and liveness checks. |

## Documentation

- [Documentation index](docs/README.md)
- [Vision](docs/product/vision.md) · [Domain model](docs/product/domain-model.md) · [Roadmap](docs/product/roadmap.md)
- [Brand](docs/product/brand.md) · [UI reference](docs/product/ui-reference.md) · [Lab scenarios](docs/product/lab-scenarios.md)
- [Database migrations](docs/database-migrations.md)
- [ADR 0001 — Projects, POCs and studies are one entity](docs/adr/0001-unified-project-entity.md)
- [ADR 0002 — Every task belongs to exactly one project](docs/adr/0002-tasks-belong-to-project.md)
- [ADR 0003 — Progress is calculated](docs/adr/0003-calculated-progress.md)
- [ADR 0004 — Soft delete](docs/adr/0004-soft-delete.md)
- [ADR 0005 — No auth in V1](docs/adr/0005-no-auth-in-v1.md)
- [ADR 0006 — Angular front end](docs/adr/0006-angular-frontend.md)
- [ADR 0007 — Learning lab principle](docs/adr/0007-learning-lab-principle.md)
- [ADR 0008 — Design as the north star](docs/adr/0008-design-north-star.md)
- [ADR 0009 — CI and CD on Jenkins](docs/adr/0009-jenkins-ci.md)

<details>
  <summary><strong>Roadmap</strong></summary>

### V1 — Core product

- [x] M0 (in progress): Project API, pagination, CI, unit tests
- [ ] M0: Angular app with base layout
- [ ] M1 Technologies
- [ ] M2 Projects and Tasks
- [ ] M3 Topics
- [ ] M4 Dashboard

### V2 and V3

- [ ] V2 Platform and Lab: identity, observability, architecture, data, delivery, advanced front end
- [ ] V3 Planning and Focus: planning, agenda, focus sessions, active learning
- [ ] V4+ Distributed systems: Saga and workflow engines, resilience, idempotency, Kafka and RabbitMQ in depth, CDC, CQRS, service mesh, CRDTs, multi-region, chaos engineering

Details in [docs/product/roadmap.md](docs/product/roadmap.md).

</details>

## Contributing

1. Fork the repository.
2. Create a branch: `git switch -c feat/my-improvement`.
3. Follow [AGENTS.md](AGENTS.md): English in code and docs, clear layer boundaries, and update the `.http` file and Postman collection when a route changes.
4. Run `dotnet build` and `dotnet test` on the solution.
5. Commit using Conventional Commits (`feat:`, `fix:`, `test:`).
6. Open a pull request.

## License

Distributed under the **Apache 2.0** license. <!-- TODO: the LICENSE file is missing from the repository; add it. -->

## Contact

- **LinkedIn:** [Adolfosp](https://www.linkedin.com/in/adolfosp/)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

<div align="center">
  <br>
  Study with intent, build to learn.
</div>
