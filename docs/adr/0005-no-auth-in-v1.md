# ADR-0005: No login and no `user_id` in V1

Status: Accepted
Date: 2026-11-16

## Context

The system starts as a personal tool. The design shows a logged user, and multi-user was mentioned as a possibility.

## Decision

V1 has no authentication and no `user_id` columns. Multi-user comes in V2 (Epic E5) as a learning goal: OIDC/JWT with Keycloak, then a migration that adds `user_id` and a global filter per user.

## Consequences

- V1 is simpler and faster to deliver.
- The V2 migration must assign existing data to the first user.
- The API must not be exposed to the internet before V2.
