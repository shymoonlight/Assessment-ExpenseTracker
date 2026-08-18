# Expense Tracker assessment

A .NET Minimal API and Angular single-page application for creating, listing,
filtering, deleting, and summarizing expenses.

## Run the solution

### API

```powershell
cd C:\Assessment\Back\ExpenseTracker\ExpenseTracker
dotnet run --launch-profile https
```

The API runs at `https://localhost:7036` and exposes OpenAPI in development.

### Frontend

```powershell
cd C:\Assessment\Front
npm install
npm start
```

Open `http://localhost:4200`.

## Verify

```powershell
cd C:\Assessment\Back\ExpenseTracker
dotnet test

cd C:\Assessment\Front
npm run build
```

## Design decisions and trade-offs

- The API uses a singleton in-memory `ConcurrentDictionary` because persistence
  was outside the assessment scope. Data is intentionally lost when the API
  restarts.
- The service takes snapshots before LINQ queries so each response is based on
  a stable set of expenses while concurrent requests remain safe.
- Validation is repeated by the API even though the Angular form validates
  locally. The API is the authoritative trust boundary and returns standard
  validation-problem responses.
- Categories are trimmed and handled case-insensitively for filtering and
  summaries.
- The Angular development proxy keeps the local setup small and avoids adding
  development-only CORS policy to the API.
- Structured logs contain expense IDs and categories, but omit descriptions
  and amounts to avoid unnecessarily recording financial details.

## Production considerations

Given more time, the in-memory store would be replaced by durable persistence
with pagination and optimistic concurrency. Authentication, authorization,
rate limiting, health checks, broader integration tests, telemetry export, and
deployment configuration would also be added according to the hosting target.
