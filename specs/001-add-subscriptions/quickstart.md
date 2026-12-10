# Quickstart Validation: Add RSS Subscriptions

## Prerequisites

- Backend: ASP.NET Core Web API at `http://localhost:5151`
- Frontend: Blazor WebAssembly at `http://localhost:5213`
- API configuration: `frontend/RSSFeedReader.UI/wwwroot/appsettings.json`
- CORS origin: `http://localhost:5213`

## Start the Application

From the repository root:

```powershell
dotnet run --project backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet run --project frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
```

Open `http://localhost:5213` in a browser.

## Validation Scenarios

1. Open the application with an empty backend collection.
   - Expected: the subscription view shows an empty state.
2. Enter a sample text string or feed URL and select add.
   - Expected: the subscription appears in the list within 1 second.
3. Refresh or revisit the subscription list.
   - Expected: current in-session subscriptions remain visible.
4. Enter only whitespace and select add.
   - Expected: no subscription is added and an input prompt is shown.
5. Restart the backend process.
   - Expected: the subscription list is empty.

## API Validation

List subscriptions:

```powershell
Invoke-RestMethod -Uri "http://localhost:5151/api/subscriptions"
```

Add subscription text:

```powershell
Invoke-RestMethod -Method Post `
  -Uri "http://localhost:5151/api/subscriptions" `
  -ContentType "application/json" `
  -Body '{"urlText":"https://devblogs.microsoft.com/dotnet/feed/"}'
```

List again:

```powershell
Invoke-RestMethod -Uri "http://localhost:5151/api/subscriptions"
```

No API call in this MVP fetches or parses RSS/Atom content.
