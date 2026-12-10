# Implementation Plan: Add RSS Subscriptions

**Branch**: `001-add-subscriptions` | **Date**: 2026-12-10 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-add-subscriptions/spec.md`

## Summary

Implement the smallest single-user RSS/Atom subscription-management MVP. A Blazor WebAssembly
frontend will submit feed URL text to an ASP.NET Core Web API, and the API will retain subscriptions
in an in-memory collection for the lifetime of the backend process. The plan excludes feed fetching,
feed parsing, persistence, removal, duplicate policy, and other post-MVP capabilities.

## Technical Context

**Language/Version**: C# on .NET 8

**Primary Dependencies**: ASP.NET Core Web API, Blazor WebAssembly

**Storage**: In-memory collection only

**Testing**: xUnit unit and integration tests

**Target Platform**: Localhost on Windows, macOS, or Linux

**Project Type**: Web application with separate frontend and backend

**Performance Goals**: Added subscriptions appear within 1 second on the local MVP

**Constraints**: No feed network calls, parsing, database, authentication, or removal behavior

**Scale/Scope**: One local user and a small in-memory subscription list

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-Design Gates

- **Pass**: MVP scope is limited to add/list subscription behavior.
- **Pass**: ASP.NET Core Web API and Blazor WebAssembly separate backend and frontend concerns.
- **Pass**: In-memory storage is explicitly allowed for the MVP.
- **Pass**: No database, feed HTTP client, parser, or background service is planned.
- **Pass**: Template cleanup and routing verification are included as foundational work.
- **Pass**: Unit, integration, build, and local smoke validation are included.

### Post-Design Re-evaluation

- The API contract exposes only list and add operations.
- The data model contains one `Subscription` entity with URL text.
- The design introduces no persistence or feed-processing dependencies.
- The quickstart verifies empty input, add/list behavior, and session-only storage.

## Project Structure

### Documentation (this feature)

```text
specs/001-add-subscriptions/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── openapi.yaml
└── tasks.md
```

### Source Code (repository root)

```text
backend/RSSFeedReader.Api/
├── Controllers/
├── Models/
├── Properties/
├── Services/
└── Program.cs

backend/RSSFeedReader.Api.Tests/
├── Contract/
├── Integration/
└── Unit/

frontend/RSSFeedReader.UI/
├── Layout/
├── Pages/
├── Services/
├── wwwroot/
└── Program.cs

frontend/RSSFeedReader.UI.Tests/
└── Unit/
```

**Structure Decision**: Use the web application structure because stakeholder documentation
explicitly requires separate ASP.NET Core Web API and Blazor WebAssembly projects.

## Complexity Tracking

No constitution violations require complexity justification.
