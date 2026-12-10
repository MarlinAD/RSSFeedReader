# Phase 1 Data Model: Add RSS Subscriptions

## Subscription

The only entity in the MVP is a subscription.

| Field | Type | Required | Constraints | Source |
|-------|------|----------|-------------|--------|
| `UrlText` | String | Yes | Non-empty after trimming; stored as entered text | spec FR-001, FR-002, FR-005 |
| `Id` | Integer | Yes | Unique within the in-memory process; assigned by the backend | Internal identity |

The MVP does not provide entities for feed items, users, or settings.

## Validation Rules

- `UrlText` MUST not be empty or contain only whitespace.
- `UrlText` MUST not be normalized or validated as an actual URL.
- `UrlText` MAY be duplicated because no duplicate policy is specified.
- Subscriptions MUST remain in memory for the lifetime of the backend process.
- Restarting the backend or frontend MUST reset the collection.

## Relationships

No relationships are needed. The application is for one local user, and all subscriptions belong
to that user's in-session collection.

## State

Subscriptions have no lifecycle state in the MVP. Each record exists only in the in-memory collection
after a successful add operation and is removed only when the process restarts.
