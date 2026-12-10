# Tasks: Add RSS Subscriptions

**Input**: Design documents from `specs/001-add-subscriptions/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml`

**Tests**: Included because the project constitution requires focused automated unit and integration
tests for production behavior and API/frontend communication.

**Organization**: Tasks are grouped by user story to enable independently verifiable increments.

## Phase 1: Setup

**Purpose**: Create the documented solution and project structure.

- [ ] T001 Create `RSSFeedReader.sln` at the repository root and initialize the .NET 8 solution.
- [ ] T002 [P] Create the ASP.NET Core Web API project at `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj` and add it to `RSSFeedReader.sln`.
- [ ] T003 [P] Create the Blazor WebAssembly project at `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj` and add it to `RSSFeedReader.sln`.
- [ ] T004 Create `backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj`, reference `backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj`, add xUnit and `Microsoft.AspNetCore.Mvc.Testing` dependencies, and add the test project to `RSSFeedReader.sln`.
- [ ] T005 Create `frontend/RSSFeedReader.UI.Tests/RSSFeedReader.UI.Tests.csproj`, reference `frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj`, add xUnit and `Microsoft.AspNetCore.Mvc.Testing` dependencies, and add the test project to `RSSFeedReader.sln`.

---

## Phase 2: Foundational

**Purpose**: Configure reliable local API/frontend communication and establish a clean UI route
before feature implementation.

**⚠️ CRITICAL**: Complete this phase before either user story.

- [ ] T006 Configure the backend URL `http://localhost:5151` and frontend URL `http://localhost:5213` in `backend/RSSFeedReader.Api/Properties/launchSettings.json` and `frontend/RSSFeedReader.UI/Properties/launchSettings.json`.
- [ ] T007 Configure `frontend/RSSFeedReader.UI/wwwroot/appsettings.json` to use the backend API base URL `http://localhost:5151/api/`.
- [ ] T008 Configure backend CORS in `backend/RSSFeedReader.Api/Program.cs` to allow only the configured frontend origin `http://localhost:5213`, and expose the application entry point for `WebApplicationFactory` integration tests.
- [ ] T009 Remove the template `Home.razor`, `Counter.razor`, and `Weather.razor` pages and their navigation entries from `frontend/RSSFeedReader.UI/Pages/` and `frontend/RSSFeedReader.UI/Layout/NavMenu.razor`, ensuring there is exactly one root route.
- [ ] T010 Build `RSSFeedReader.sln` and verify the frontend starts without ambiguous route errors before feature work begins.

**Checkpoint**: Solution builds, local ports and CORS are coordinated, and routing is clean.

---

## Phase 3: User Story 1 - Add a Feed Subscription (Priority: P1)

**Goal**: Accept non-empty subscription text and keep it in memory without fetching, parsing, or
validating feed content.

**Independent Test**: Start the backend and frontend, add a sample feed URL, and verify it appears
in the current-session list; verify whitespace-only input adds nothing.

### Tests for User Story 1

- [ ] T011 [P] [US1] Add unit tests for accepting non-empty text and rejecting empty or whitespace-only text in `backend/RSSFeedReader.Api.Tests/Unit/SubscriptionStoreTests.cs`.
- [ ] T012 [P] [US1] Add API integration tests for POST success and empty-input rejection in `backend/RSSFeedReader.Api.Tests/Integration/SubscriptionsApiTests.cs`.

### Implementation for User Story 1

- [ ] T013 [US1] Create the subscription model and in-memory store in `backend/RSSFeedReader.Api/Models/Subscription.cs` and `backend/RSSFeedReader.Api/Services/SubscriptionStore.cs`; implement `Subscription.UrlText` and `Subscription.Id` according to `data-model.md` (`Subscription.UrlText`, `Subscription.Id`).
- [ ] T014 [US1] Implement POST `/api/subscriptions` with the request and response shapes in `specs/001-add-subscriptions/contracts/openapi.yaml` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`; reject empty or whitespace-only `Subscription.UrlText` as specified in `data-model.md`.
- [ ] T015 [US1] Add a subscription-entry form, empty-input prompt, and successful-add feedback to `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.
- [ ] T016 [US1] Implement the frontend POST request to the documented endpoint and update the page state after success in `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs` and `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.

**Checkpoint**: A user can submit a non-empty URL and receive visible confirmation without any feed fetch or parse operation.

---

## Phase 4: User Story 2 - View Subscriptions (Priority: P1)

**Goal**: Display every subscription held by the backend during the current process session.

**Independent Test**: Start with an empty backend and verify an empty state; add one or more
subscriptions and verify each URL appears. Restart the backend and verify the list is empty.

### Tests for User Story 2

- [ ] T017 [P] [US2] Add API integration tests for GET `/api/subscriptions` returning an empty list and all current subscriptions in `backend/RSSFeedReader.Api.Tests/Integration/SubscriptionsApiTests.cs`.
- [ ] T018 [P] [US2] Add an integration test in `frontend/RSSFeedReader.UI.Tests/Integration/SubscriptionApiClientTests.cs` that uses `WebApplicationFactory` to host the backend in-process, injects its `HttpClient` into `SubscriptionApiClient`, and verifies that the frontend client loads the API's subscription response.

### Implementation for User Story 2

- [ ] T019 [US2] Implement GET `/api/subscriptions` using the in-memory store and the response schema in `specs/001-add-subscriptions/contracts/openapi.yaml` in `backend/RSSFeedReader.Api/Controllers/SubscriptionsController.cs`.
- [ ] T020 [US2] Implement frontend GET loading and render the empty state or all returned subscription URLs in `frontend/RSSFeedReader.UI/Services/SubscriptionApiClient.cs` and `frontend/RSSFeedReader.UI/Pages/Subscriptions.razor`.

**Checkpoint**: The list shows all active subscriptions, updates after an add, and resets after backend restart.

---

## Phase 5: Polish & Cross-Cutting Concerns

**Purpose**: Verify the full MVP against its design and local run instructions.

- [ ] T021 Run all unit and integration tests and build `RSSFeedReader.sln`.
- [ ] T022 Run every scenario in `specs/001-add-subscriptions/quickstart.md`, including empty input, add/list, and backend restart.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; creates the solution and projects.
- **Foundational (Phase 2)**: Depends on Setup; blocks both user stories.
- **User Story 1 (Phase 3)**: Depends on the foundational configuration and routes.
- **User Story 2 (Phase 4)**: Depends on User Story 1's shared in-memory store and add flow.
- **Polish (Phase 5)**: Depends on both user stories.

### User Story Dependencies

- **US1 (P1)**: Starts after Phase 2. Establishes the subscription model, store, POST endpoint, and add interaction.
- **US2 (P1)**: Starts after US1 because listing reads the same in-memory records created by the add flow.

### Within Each User Story

- Tests are written before the corresponding implementation and must fail until behavior is implemented.
- Implement the model/store before API endpoints and the client/UI integration.
- The UI displays only submitted URL text; it must not fetch or parse feeds.

### Parallel Opportunities

- T002 and T003 can run in parallel after T001. T004 depends on T002, and T005 depends on T003 because each test project references its corresponding application project.
- T011 and T012 can run in parallel; both precede US1 implementation. T012 uses the `WebApplicationFactory` test host configured in T004 and T008.
- T017 and T018 can run in parallel; both precede US2 implementation. T018 uses the frontend and backend project references and test-host package from T005.
- Story phases are intentionally sequential because US2 depends on the store introduced in US1.

## Parallel Example: User Story 1

```text
Task: T011 - Add subscription store unit tests in backend/RSSFeedReader.Api.Tests/Unit/SubscriptionStoreTests.cs
Task: T012 - Add POST API integration tests in backend/RSSFeedReader.Api.Tests/Integration/SubscriptionsApiTests.cs using WebApplicationFactory
```

## Implementation Strategy

### MVP First

1. Complete Setup and Foundational phases.
2. Complete User Story 1 and verify adding a subscription and rejecting blank input.
3. Complete User Story 2 and verify empty/list behavior and session-only storage.
4. Run all tests and quickstart scenarios; do not implement feed fetching, parsing, persistence, or removal.

### Incremental Delivery

1. Establish projects and local configuration.
2. Deliver add-subscription behavior with in-memory storage.
3. Deliver list behavior using the same store.
4. Verify the complete add/list experience using the quickstart guide.

## Notes

- Every task uses the required checkbox, sequential ID, optional parallel marker, story label where applicable, and explicit file path.
- `data-model.md` is the canonical source for constrained fields; T013 explicitly cites both constrained fields and T014 cites the validation field it implements.
- No duplicate-handling policy is introduced because the specification leaves it undefined.
