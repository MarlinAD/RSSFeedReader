# Phase 0 Research: Add RSS Subscriptions

## Decision: In-memory subscription storage

**Rationale**: The MVP specification and constitution require session-only storage and exclude
database persistence.

**Alternatives considered**:

- Database persistence: rejected because it exceeds MVP scope.
- Browser local storage: rejected because the stakeholder architecture assigns storage to the
  backend and the MVP requires a backend API.

## Decision: ASP.NET Core Web API with Blazor WebAssembly

**Rationale**: This matches the stakeholder TechStack document and keeps UI and backend concerns
separate while remaining cross-platform.

**Alternatives considered**:

- Blazor only: rejected because the documented responsibilities require a backend API.
- Server-rendered Blazor: rejected because the selected stakeholder stack explicitly specifies
  Blazor WebAssembly.

## Decision: Keep URL handling text-only

**Rationale**: The specification assumes valid URLs, prohibits validation, and requires only entered
text to be stored and displayed.

**Alternatives considered**:

- URL parsing or feed validation: rejected because it requires network and feed operations excluded
  by the MVP.
- Normalizing URLs: rejected because no canonical URL behavior is specified.

## Decision: Allow submitted text without URL validation

**Rationale**: Empty input is a defined edge case, but malformed or unavailable URLs are out of
scope; the MVP can store non-empty submitted text as-is.

**Alternatives considered**:

- Reject malformed URLs: rejected because this adds validation excluded by stakeholder scope.
- Deduplicate submissions: rejected because duplicate behavior is undefined and no requirement
  establishes a policy.

## Decision: Use localhost ports 5151 and 5213

**Rationale**: The stakeholder TechStack document defines these as default backend and frontend
ports and requires coordinated CORS/configuration.

**Alternatives considered**:

- Dynamic port discovery: rejected for the MVP because consistent documented ports simplify
  setup and verification.
