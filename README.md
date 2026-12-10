# Trade Management Dashboard

A small trading dashboard: an ASP.NET Core (.NET 8) API that keeps trades in memory, and a React + TypeScript web
app to list, create and close them.

This README covers how to run and test it, the defects found in the original code, what changed and why, the
notable decisions, what is left, and how AI was used.

## Requirements
- .NET 8 SDK
- Node.js 20.19+ or 22.12+ (Node 24 also works). Regenerating the API client (`npm run generate:api`)
  needs Node 22.18+; the committed client builds and runs on Node 20.19+.

## Run locally
Terminal 1:
```sh
cd api
dotnet run --project src/TradeApi --launch-profile TradeApi
```
Terminal 2:
```sh
cd web
npm install
npm run dev
```
Open http://localhost:5173. The Vite dev server proxies `/api` to http://localhost:5050. API data is held in memory and resets on restart. No database, credentials or external services are needed.

In Development, http://localhost:5050/ shows Swagger UI with every endpoint, backed by the OpenAPI document at
`/swagger/v1/swagger.json`.

## Build and test
```sh
cd api
dotnet build
dotnet test
```
```sh
cd web
npm test
npm run build
```

The API is built with warnings as errors (.NET 8 recommended analyzers, code style enforced, XML docs required on
public members) and has no ReSharper InspectCode findings (`jb inspectcode TradeManagement.sln --severity=HINT`, run in `api`).

## Regenerate the API client
The API writes its OpenAPI document to `api/openapi/TradeApi.json` on every build. The web client in
`web/src/api/generated` is generated from it with Orval. Both are committed; after changing the API:
```sh
cd api && dotnet build
cd ../web && npm run generate:api
```

## What the API does

| Endpoint | Success | Errors |
|---|---|---|
| `GET /api/trades` | 200, newest first | |
| `GET /api/trades/{id}` | 200 | 404 unknown or non-GUID id |
| `POST /api/trades` | 201 with the trade and a `Location` header | 400 with field errors; 400 for a missing or malformed body |
| `PATCH /api/trades/{id}/close` | 200 with the closed trade | 404 unknown or non-GUID id; 409 already closed |

Every error is RFC 7807 problem details (`application/problem+json`) with a stable `code` extension such as
`Trade.NotFound`, `Trade.Invalid` or `Trade.AlreadyClosed`. Validation errors list every invalid field at once,
one message per field, keyed by the JSON field name.

Create rules: `symbol` required (not blank); `side` required, `Buy` or `Sell`; `quantity` and `price` required and
greater than 0.

## What the web app does

- Trade list with loading, error and empty states; the status is shown as a badge.
- "New trade" opens the create form in a modal dialog. Fields are validated in the browser as they are filled in
  (when a field is first left, then on every change) with the same rules and messages as the API; field errors from
  the API appear under their fields, other errors above the buttons. The form is disabled while the request runs;
  on success the dialog closes and the list reloads.
- Each open trade has a Close button. It asks for confirmation; while closing, the dialog shows progress; errors such
  as 409 "already closed" appear in the dialog; the list reloads either way.
- Data is loaded when first shown and after a create or close, not when the window regains focus.

## Existing defects found

API:
- `GET /api/trades` sorted by `CreatedAt.ToString("dd/MM/yyyy")`, a day-first string: trades within a day were
  not ordered by time, and dates across months and years sorted wrongly (2 January 2027 before 31 December 2026). Now sorted by the timestamp,
  newest first, with the id as a tie-breaker.
- All trades lived in a `List<Trade>` shared by concurrent requests, which is not thread-safe once requests write.
  Now a `ConcurrentDictionary`-backed store.
- The create request used non-nullable `decimal`s, so a missing quantity or price would silently become 0. Request
  fields are now nullable and a missing value is a field error.
- Error responses had no body (an unknown route was an empty 404). Every error is now problem details.
- `Trade` was a positional record, so any code could create a trade with any id or status, or copy one with a
  different status.

Web:
- `fetch("http://localhost:5050/api/trades")` bypassed the Vite proxy and failed on CORS (the API has no CORS
  policy). Requests now use relative `/api` URLs.
- Rows were keyed by `symbol`, which repeats (React key collisions). Rows are keyed by id.
- Errors were shown as `String(e)` ("Error: ..."), and there was no loading state.
- `npm audit` reports advisories in the original dev toolchain: Vite 5.4 (high) and its esbuild (moderate). They
  affect only the dev server, not the built app. See "Unfinished".

## What changed, step by step

Each commit is one step; the commit messages have the details.

1. API integration test project (xUnit + `WebApplicationFactory`), pinning the existing behaviour first.
2. Fixed the ordering and the shared-list thread safety; problem details for every error.
3. Split the API into projects; analyzers as errors; ReSharper clean.
4. `GET /api/trades/{id}` with a `Result` type for use-case outcomes.
5. `POST /api/trades` with FluentValidation.
6. `PATCH /api/trades/{id}/close` as one atomic store operation.
7. OpenAPI document written at build time.
8. Web client generated with Orval (TanStack Query hooks); web defects fixed; Vitest + Testing Library.
9. Web app split into components; list loading, error and empty states.
10. Create form in a modal dialog, then the close action with a confirmation dialog.
11. Smaller follow-ups: no refetch on window focus, field validation while typing, Swagger UI at the API root,
    shorter comments.

Tests were written before each change and seen failing first where practical. Totals: API 26 unit and 49
integration tests; web 60 tests.

## Notable decisions

Architecture
- The API is split into projects: `TradeApi` (host: endpoints, composition root), `TradeApi.Application` (use
  cases as vertical slices, ports), `TradeApi.Domain` (entities) and `TradeApi.Infrastructure` (in-memory store,
  seed data). Inner layers do not depend on ASP.NET Core. Handlers sit behind interfaces; only the composition root
  names implementations.
- Use cases return `Result<T>` with a `ResultError` (`Validation`, `NotFound`, `Conflict`) instead of nulls or
  exceptions; the host maps errors to problem details. Small and hand-written: three types did not justify a package.
- Responses use a `TradeResponse` DTO rather than the domain entity.

Domain and store
- `Trade` is an immutable sealed class. `Trade.Open(...)` is the only way to create one (new id, status Open);
  `Close()` returns a closed copy and refuses an already closed trade. Ids are created with the trade, so the store
  adds complete aggregates.
- The store is a `ConcurrentDictionary` rather than `IMemoryCache` (eviction would lose trades, no enumeration on
  .NET 8, no atomic compare-and-swap) or a `Dictionary` with a lock.
- Closing is one atomic store operation, `ITradeStore.TryClose`; for a database it would be
  `UPDATE ... WHERE Id = @id AND Status = 'Open'`. The in-memory store does a compare-and-swap of the entry, which
  is a reference check because `Trade` is a class. The handler reads the trade only when closing fails, to choose
  404 or 409. Twenty concurrent closes of one trade give exactly one 200.
- Creation time comes from an injected `TimeProvider`, so tests control the clock.
- The list is newest first; the original intent was unclear.

Validation and errors
- FluentValidation for request rules; the original README's "no NuGet packages" described the starting point, not
  a constraint. The symbol is only required (the spec names no other rule) and is stored as sent: no trimming or
  upper-casing.
- `side` binds to the `TradeSide` enum with the default converter: names in any case and 0/1 are accepted; an
  undefined number is a `side` field error; an unknown name fails JSON binding and gives the generic malformed-body
  400.
- A missing or malformed body is answered by an exception handler with `ThrowOnBadRequest` enabled in every
  environment, so the response does not depend on the environment.
- Non-GUID ids are a 404 through the `{id:guid}` route constraint.
- Close returns 200 with the closed trade, so the client can show it without another request.

API contract and client
- Swashbuckle (10.3.1, the last version for .NET 8) generates the OpenAPI document; it is written to
  `api/openapi/TradeApi.json` on build and committed, so the client can be generated without running the API.
  Endpoints declare their problem responses, and a schema filter marks non-nullable properties required so the
  generated types are not all optional.
- Orval generates TanStack Query hooks from the document. A small fetch wrapper turns every error response into an
  `ApiError` (status, code, field errors, message), and the hooks are typed with it.
- The browser-side zod schema restates the API's rules and messages by hand. Generating it from the API was tried:
  the package that puts FluentValidation rules into the OpenAPI document (MicroElements) is built for an older
  Swashbuckle on .NET 8 and fails at runtime with Swashbuckle 10.

Web
- One component per folder with its props type and an `index.ts`; each module folder exports only what other
  modules use. Shared components (`Modal`, `ConfirmDialog`, `FormField`, loading/error/empty messages) live in
  `src/components`.
- The modal is the native `<dialog>` element (no package). Closing a trade asks for confirmation, because it
  cannot be undone.
- react-hook-form + zod for the form. The close dialog stays mounted after its trade turns Closed, so a 409 message
  is not removed by the list refresh (found while testing in the browser and covered by a test).

## Packages added

API: FluentValidation 12.2.0 (validation); Swashbuckle.AspNetCore SwaggerGen, Swagger and SwaggerUI 10.3.1 and
Microsoft.Extensions.ApiDescription.Server 8.0.34 (OpenAPI document and Swagger UI); xunit 2.9.3,
xunit.runner.visualstudio 3.1.5, Microsoft.NET.Test.Sdk 17.14.1 and Microsoft.AspNetCore.Mvc.Testing 8.0.34
(tests). Versions are managed centrally in `api/Directory.Packages.props`.

Web: @tanstack/react-query 5, react-hook-form 7, zod 4 and @hookform/resolvers 7; development only: orval 8,
vitest 3, jsdom 29, @testing-library/react 16 and @testing-library/dom 10.

## Unfinished and known limitations

- Upgrade Vite 5 to 8 and Vitest 3 to 5. `npm audit` reports 5 advisories (2 critical, 1 high, 2 moderate), all in
  the dev server and test runner: Vite 5.4 and its esbuild come from the original project, Vitest 3's tinypool and
  @vitest/mocker from the version that still supports Vite 5. Kept to stay on the original toolchain.
- Generate the browser validation from the API's rules instead of restating them (needs Swashbuckle and the
  MicroElements package on matching versions).
- Malformed request bodies are logged at error level by the exception handler; .NET 8 cannot lower the level for
  one exception type without a custom logger filter.
- After a 409 the confirmation dialog's button stays enabled; pressing it again returns the same 409.

## With more time

- Responsive and adaptive design: the layout targets desktop screens; the table, header and dialogs need a
  small-screen design.
- Test coverage reports for both sides (coverlet for the API, Vitest coverage for the web app), published and
  checked against thresholds.
- Decimal precision: the API uses `decimal`, but quantity and price travel as JSON numbers and become JavaScript
  floating-point numbers, so precision can be lost; send them as strings or limit their scale. Format prices,
  quantities and dates for the user's locale in the table.
- CI quality gates: build, tests with coverage thresholds, ReSharper inspection and `npm audit`, failing when the
  committed OpenAPI document or generated client is out of date; Playwright end-to-end tests with automated
  accessibility checks (axe).
- Pagination, sorting and filtering of the trade list, done by the API (query parameters, total count) and driven
  by the table: page controls and sortable column headers. The list is currently returned whole, newest first.
- If trades become editable: a version per trade, sent as an ETag and checked through `If-Match`, so an edit based
  on a stale copy is rejected. Closing already rejects a second close with 409.
- An audit trail and Docker.

## AI disclosure

This work was done with Claude Code (Anthropic's Claude Opus 5.5) in an interactive session. The AI wrote most of
the code, tests and commit messages; I directed it step by step, reviewed every change before it was committed
(the AI could not commit without my approval), and made the design decisions. Many of them were corrections of the
AI's first proposal, for example:

- vertical slices in separate projects, handlers behind interfaces, one type per file;
- the `Result` pattern instead of nullable returns, and XML docs on every public member;
- FluentValidation instead of a hand-written validator, and removing a symbol length limit the AI had invented;
- `side` as an enum, no input normalization, `Trade.Open` with ids created with the trade;
- an atomic `TryClose` store operation instead of a read-and-retry loop, and `Trade` as a class rather than a record;
- an Orval-generated client instead of a hand-written one;
- the frontend structure (component folders, props files, `index.ts` exports, shared components), the modal form,
  confirmation before closing, validation while typing, Swagger UI, and no comments on obvious code.
