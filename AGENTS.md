# AGENTS.md

## Project

Skill Schedule is a study routine organization project. The backend is a .NET API solution with separate projects for API, application, contracts, domain, infrastructure, Aspire app host, service defaults, and infrastructure tests.

## Product Context

Read these before planning or changing behavior:

- `docs/product/vision.md`: purpose and principles.
- `docs/product/domain-model.md`: entities, enums and business rules.
- `docs/product/roadmap.md`: what each version delivers.
- `docs/adr/`: decisions already taken. Do not contradict them without a new ADR.

## Repository Layout

- `Skill-Schedule-API/Skill-Schedule-API.slnx`: main solution file.
- `Skill-Schedule-API/Skill-Schedule-API/`: ASP.NET Core API project.
- `Skill-Schedule-API.Application/`: application layer and dependency injection.
- `Skill-Schedule-API.Contracts/`: DTOs and public contracts.
- `Skill-Schedule-API.Domain/`: domain entities and rules.
- `Skill-Schedule-API.Infra/`: infrastructure, persistence models, and database context.
- `Skill-Schedule-API.Infra.Tests/`: infrastructure and architecture tests.
- `design/`: design/reference image assets.

## Development Notes

- Always use English in code and documentation, including identifiers, comments, file contents, API request descriptions, and newly added technical text.
- Keep layer boundaries clear:
  - API controllers should orchestrate HTTP concerns.
  - Application should contain use-case coordination.
  - Domain should keep business concepts and rules.
  - Infra should keep persistence and external service details.
  - Contracts should keep DTOs and API-facing shapes.
- Prefer existing project naming and folder conventions before adding new structure.
- Keep nullable reference types enabled and avoid suppressions unless the reason is explicit.
- Use dependency injection extensions already present in each layer when adding services.
- Do not remove or overwrite in-progress user changes without explicit approval.

## API Request Documentation

- Whenever an API route is created or changed, update both request collections:
  - `Skill-Schedule-API/Skill-Schedule-API/SkillScheduleAPI.http`.
  - `docs/SkillScheduleAPI.postman_collection.json`.
- Keep every controller route represented in both files, including its HTTP method, path, parameters, headers, and example request body when applicable.
- Keep shared base URLs and reusable example values in variables so the requests remain easy to run locally.

## Container and Infrastructure Resource Limits

- Whenever a Docker Compose file, Docker Swarm stack, Kubernetes manifest, or any other container orchestration or deployment technology is created or changed, declare explicit resource limits for every service.
- Set CPU and memory limits (and reservations when the technology supports them) to the minimum viable values the service needs to run, never generous or unlimited defaults.
- Rationale: running with minimal hardware exposes memory leaks, slow startups, inefficient queries, and capacity problems early in development, instead of only in production.
- Raise a limit only when there is measured evidence that the service needs more, and document the reason next to the value (for example, in a comment).
- Keep limits configurable through variables or environment files when the technology allows, so they can be tuned per environment without editing the manifest.

## Formatting

- Visual Studio should read the root `.editorconfig`.
- C# files use 4 spaces.
- Project, solution, JSON, YAML, and XML files use 2 spaces.
- Files use UTF-8, CRLF line endings, final newline, and trimmed trailing whitespace by default.

## Validation

Use the solution file when possible:

```powershell
dotnet build .\Skill-Schedule-API\Skill-Schedule-API.slnx
dotnet test .\Skill-Schedule-API\Skill-Schedule-API.slnx
```

If the installed SDK does not support the target framework, mention that in the final result instead of changing the target framework.


