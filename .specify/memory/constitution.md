<!--
Sync Impact Report:
- Version change: template placeholders -> 1.0.0
- Modified principles: entire constitution replaced the placeholder scaffold
- Added sections: Project Constraints and Development Workflow
- Removed sections: none
- Follow-up TODOs: Ratification date is unknown
-->

# RSS Feed Reader Constitution

## Core Principles

### I. Security and Safe External Content

The application MUST treat URLs, feed data, configuration values, and rendered content as
untrusted input. API endpoints MUST validate request data, backend CORS MUST allow only the
configured frontend origin, and the frontend MUST not contain credentials or secrets. When rich
HTML is introduced, it MUST be sanitized before display. Network operations MUST use timeouts and
bounded retries, and failures MUST be returned as safe, user-appropriate error responses.

### II. Maintainable Separation of Concerns

The ASP.NET Core Web API and Blazor WebAssembly projects MUST preserve their separate
responsibilities: the backend owns data access and feed operations, while the frontend owns user
interaction and presentation. Runtime configuration MUST come from `appsettings.json`, launch
settings, or environment configuration rather than duplicated constants. Shared models and
contracts MUST use explicit names and remain independent of UI-only state.

### III. Testable and High-Quality Code

Production behavior MUST be covered by focused automated tests before changes are declared
complete. Add unit tests for validation and data transformations and integration tests for API
contracts and frontend-backend communication. Builds MUST complete without warnings promoted to
errors or routing conflicts, and public behavior MUST include observable success and failure paths.

### IV. Operational Clarity and Reproducible Setup

Backend and frontend configuration MUST use the documented localhost ports consistently across
launch settings and frontend API configuration. Developer setup MUST include a clean build and a
verified backend/frontend connection. Logging MUST capture actionable operational context without
recording credentials, request secrets, or unnecessary personal data.

### V. Scope Discipline and Incremental Delivery

Feature work MUST implement MVP behavior before Extended-MVP or post-MVP enhancements unless the
constitution or stakeholder-approved scope changes. The MVP MUST provide add-subscription and
list-subscription behavior with in-memory storage and no feed fetching, parsing, or persistence.
New dependencies and infrastructure MUST be justified only when required for the active scope.

## Project Constraints

- The current architecture MUST use ASP.NET Core Web API for the backend and Blazor WebAssembly
  for the frontend.
- The MVP MUST remain cross-platform and run locally on Windows, macOS, and Linux.
- The MVP MUST not require a database, HTTP feed client, feed parsing library, background polling,
  or removal/persistence behavior.
- Configuration MUST keep backend and frontend ports aligned and CORS restricted to the configured
  frontend origin.
- Template demo pages and routes MUST be removed and routing MUST be verified before MVP feature
  implementation begins.

## Development Workflow

- Specifications MUST identify the MVP scope separately from deferred features.
- Plans MUST document architecture decisions, configuration, tests, and scope boundaries.
- Implementation tasks MUST be ordered so foundational setup, cleanup, and routing verification
  occur before feature implementation.
- Changes MUST pass the relevant unit, integration, build, and local smoke checks before merge.
- Security-sensitive or externally exposed behavior MUST receive an explicit review for validation,
  error handling, configuration, and data exposure.
- Constitution amendments require an update to this document, a semantic version bump, and a
  sync impact report describing affected principles and sections.

## Governance

This constitution supersedes informal conventions and project preferences. A change is a PATCH for
wording or clarification, a MINOR for a new or materially expanded principle or section, and a
MAJOR for removal or incompatible redefinition of existing principles. All implementation plans,
reviews, and specifications MUST demonstrate compliance with the current principles. Deviations
require documented rationale and approval before implementation.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): unknown adoption date |
**Last Amended**: 2026-12-10
