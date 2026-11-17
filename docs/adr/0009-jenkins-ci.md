# ADR-0009: CI and CD run on Jenkins

Status: Accepted
Date: 2026-11-16

## Context

The author already runs a Jenkins server in their own infrastructure. The repository stays on GitHub, and `.github/workflows` is empty.

## Decision

Use Jenkins for continuous integration and delivery, with a `Jenkinsfile` stored in the repository. Do not use GitHub Actions.

## Consequences

- The pipeline is code (`Jenkinsfile`) and is versioned with the project.
- The build agent needs the .NET 10 SDK, or it runs inside the `mcr.microsoft.com/dotnet/sdk:10.0` container.
- Jenkins must know about pushes: a GitHub webhook if Jenkins is reachable from the internet, or periodic repository polling if it is only on the local network.
- GitHub-specific tools are replaced: SonarQube instead of CodeQL, and Renovate or `dotnet list package --vulnerable` instead of Dependabot.
- The empty `.github/workflows` folder can be removed.
