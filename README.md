# Trade Management Dashboard

## TL;DR

- **[What was built](#what-was-built):** endpoints to get, create and close a trade, and a page with the trade list, a create form and closing. All requirements of the exercise are met.
- **[Getting started](#getting-started):** run the API and the web app in two terminals, then open http://localhost:5173. There are 64 API tests and 36 frontend tests.
- **[Defects](#defects-found-and-fixed):** the trade list never loaded, the order was wrong, the storage was not safe for parallel requests, and Vite had known vulnerabilities.
- **[Decisions](#decisions):** one format for all errors, closing a trade under a lock, tests before code, refreshing the list every five seconds.
- **[Not done](#limitations-and-next-steps):** paging, sorting by column, filters, logging and a database, each with a note on how I would do it.
- **[AI](#use-of-ai):** I used Claude Code as a development tool.

The history is easiest to read commit by commit: first the fixes for existing defects, then the tests, then the endpoints one at a time, then the page step by step.

## What was built

### API

| Request | Success | Errors |
|---|---|---|
| `GET /api/trades` | 200, newest trades first | |
| `GET /api/trades/{id}` | 200 with the trade | 404 |
| `POST /api/trades` | 201 with the trade and its address in `Location` | 400 with a message for every invalid field |
| `PATCH /api/trades/{id}/close` | 200 with the closed trade | 404; 409 if the trade is already closed |

Example body for creating a trade:

```json
{ "symbol": "EURUSD", "side": "Buy", "quantity": 1000, "price": 1.05 }
```

### Page

- **Trade list.** A placeholder table appears when loading takes longer than 200 ms. An empty list and a failed load have their own messages, and a failed load can be tried again.
- **Create form.** Errors appear next to their fields, the input is kept after an error, and a double click does not create two trades.
- **Closing.** Only for open trades, and only after a confirmation. If someone else has already closed the trade, the page says so and shows the new status.
- **Auto-refresh** every five seconds. It can be switched off, and the time of the last update is shown next to it.

## Getting started

### Requirements

- .NET 8 SDK
- Node.js 20.19+ or 22.12+ (Node 24 also works)

No database, credentials or external services are needed. Data is held in memory and resets when the API restarts.

### Run

Terminal 1:

```sh
cd api
dotnet run --launch-profile TradeApi
```

Terminal 2:

```sh
cd web
npm ci
npm run dev
```

Open http://localhost:5173. The Vite dev server proxies `/api` to http://localhost:5050.

### Test

API, from the root of the repository:

```sh
dotnet test api.tests
```

Frontend, after `npm ci`:

```sh
cd web
npm test
```

On Windows, stop the running API before running its tests: it locks a file that has to be rebuilt.

### Build

```sh
cd web
npm ci
npm run build
```

```sh
cd api
dotnet build
```

The backend deliberately targets .NET 8 and uses no NuGet packages. Only the test project `api.tests` needs them.

### Where things are

```
api/        the API: endpoints, request validation, storage
api.tests/  API tests: over HTTP, and separately for the storage
web/src/    the page: list, form, confirmation dialog, data loading, API client and tests
```

## Defects found and fixed

Defects in the original code, the most serious first.

| Defect | What I changed and why | Commit |
|---|---|---|
| **The trade list never loaded.** The page called `http://localhost:5050` directly, and the browser blocked the response | A relative `/api/trades` address that goes through the Vite proxy. The API did not have to be opened to other sites with CORS | `580cd07` |
| **The order was wrong.** Dates were compared as `dd/MM/yyyy` text: the time was ignored, and days switched places around a month end | Sorting by the creation time itself, newest first | `6de7ba9` |
| **The storage was not safe for parallel requests.** With creating and closing added, a plain `List` would lose trades and let one trade be closed twice | A separate `TradeStore` class with a lock | `340f815`, `5cc79b9`, `f68cf5b` |
| **Vulnerabilities in Vite 5.4.** On Windows, any website could reach the dev server while `npm run dev` was running | Vite 6.4, the closest version with the fixes | `39a8ffd` |
| **The API accepted any `Host`.** A website could get around the browser's protection by pointing its own domain at this computer (DNS rebinding) | Only `localhost`, `127.0.0.1` and `[::1]` are accepted | `192a7e4` |
| **Errors had no useful body,** and in Development they would have contained a stack trace | One `ProblemDetails` format for all errors | `031cb50`, `5cc79b9` |
| **The user saw technical text** such as `TypeError: Failed to fetch`, and an old error could stay above a loaded list | Plain messages; an outdated request is cancelled | `39a8ffd`, `192a7e4` |
| **Table rows used the symbol as their key,** but symbols repeat, so React could mix up rows | The key is the trade `id` | `580cd07` |
| **Faint field borders:** a contrast of 1.7:1, below the required 3:1 | A darker colour, 3.5:1 | `5149d19` |
| **Small things:** a TypeScript cache file was not ignored by git, there was no favicon, and the subtitle of the page was text from the exercise | Fixed | `580cd07`, `192a7e4` |
| **README instructions:** commands with `&&` did not work in Windows PowerShell 5.1, and the build steps did not mention `npm ci` | One command per line | this README |

## Decisions

### Closing a trade: one lock for the check and the change

`TradeStore` checks the status and changes it under one `lock`. When several requests close the same trade at once, exactly one succeeds and the others get 409. A test with parallel requests confirms this.

I also considered `ConcurrentDictionary`. In a benchmark it was roughly 5 to 8 times faster for single trades, but 1.6 to 3 times slower as soon as 1% of the operations read the whole list, and the list is exactly what the page reads. The `lock` is simpler here and more than fast enough.

### One format for all errors

Every error is returned as `ProblemDetails`, including those that never reach the endpoint code: an unknown address, an unsupported method, JSON that cannot be read. The client does not have to handle different kinds of responses.

`ThrowOnBadRequest` is switched off on purpose. Otherwise, in Development, unreadable JSON would become a 500 instead of a 400. The downside is that exception details appear only in the API console.

### Request validation without libraries

`CreateTradeRequest` checks its own fields and creates the trade. Attributes such as `[Required]` work automatically in minimal APIs only from .NET 10 on, and FluentValidation would add a package to a backend that is meant to have none. For four fields a plain method is enough.

The request is separate from the `Trade` model, so a client cannot set the `id`, the status or the creation time.

### Tests first

The tests for the endpoints and the page were written before the implementation, as the commit history shows. Most API tests go through HTTP and check routes, JSON and status codes. The storage is tested separately, including race conditions. The page tests use the page like a person would and replace only the server. To make sure the tests really catch mistakes, the code was broken on purpose to see which of them fail.

### The list always shows what the server has

After creating or closing a trade the list is loaded again instead of being changed on the client. API responses are not cached (`Cache-Control: no-store`): for trading data a stale status is worse than an extra request.

Changes made by others arrive with the refresh every five seconds. I chose polling over a permanent connection because it is much simpler and enough for one list. It never sends a second request while one is running, pauses in a hidden tab, and keeps the list with a warning when a refresh fails.

### A flat folder structure

The API has one entity and seven files, so folders would only add clicks. With new entities I would split the code by entity (`Trades/`, `Accounts/`). If the logic around trades alone grew, I would split it by type (`Endpoints/`, `Models/`, `Services/`).

<details>
<summary>Smaller decisions</summary>

- **Newest trades first.** The exercise does not specify an order; this is my choice for a page like this.
- **A malformed `id` gives 404,** not 400: there is no such trade.
- **`side` accepts only `Buy` and `Sell`,** case-sensitive. `Enum.TryParse` would also accept `"7"`.
- **The symbol** is trimmed, converted to upper case and can have up to 20 characters: crypto pairs are often longer than six.
- **The form does not preselect a side:** a ready-made `Buy` is easy to overlook.
- **The confirmation dialog and the side list** use the native `<dialog>` and `<select>`, so the keyboard and screen readers work without extra code. In browsers without `appearance: base-select` the list looks like the system one.
- **The frontend test tools** are in versions that run on every Node version listed above. The newest ones need Node 22.
- **`nuget.config`** allows packages only from nuget.org, whatever other sources are set up on the machine.

</details>

## Limitations and next steps

### Limitations

- Data lives in memory: after a restart the API has the initial trades again, with new `id`s.
- The number of trades is not limited, quantity and price have no upper bound, and the characters of a symbol are not checked.
- JavaScript stores numbers less precisely than `decimal` in C#: the page rounds values longer than about 15 significant digits.
- The frontend tests replace the server. An API test fixes the response format, but there is no end-to-end test: the page was checked together with the API by hand.
- Not verified: building with the .NET 8 SDK itself (SDK 9 and 11 were used, targeting .NET 8), macOS, Linux, Firefox and Safari.

### What I would add with more time

- **Paging.** Every request currently returns all trades. I would sort by creation time and `id`, so that the order is exact, and ask for "the next 20 after this trade" instead of a page number, so that a new trade does not shift the pages. I left it out because there are only ten trades and the response format would have to change.
- **Sorting by column and filters** by symbol, side, status and period. On the server, not in the browser: with paging, the client has only one page.
- **Protection against duplicate trades** (an idempotency key) when the connection drops after sending: the client sends a unique key in an `Idempotency-Key` header, and the server answers a repeated key with the trade it has already created.
- **Logging and request tracing.** Today there are only the framework's own logs: several lines for every request and nothing about the trades. I would log what happens to trades (created, closed, rejected and why) and one summary line per request. Every request would have a `traceId` in the logs and in error responses, which makes it easy to find the request a user reports.
- **An end-to-end test** of the whole chain in a browser.

### What I would change for a real trading application

- **A database.** Closing has to stay atomic. A transaction alone is not enough, because two requests can both read the status `Open`. I would use a single `UPDATE ... WHERE Id = @id AND Status = 'Open'`: it stays correct with several servers, while a lock in memory protects only one.
- **Sign-in, permissions, HTTPS** and a record of who created and closed each trade.
- **Pushing changes to clients,** for example with SignalR, instead of polling every five seconds.
- **OpenTelemetry:** traces, logs and metrics of all services in one place. I did not use it here because it needs NuGet packages.
- **A cache** for data that rarely changes, such as the list of instruments. The trades themselves do not need one.
- **.NET 10:** support for .NET 8 has ended. Request validation could then move to the built-in attributes.

## Use of AI

I used Claude Code (model Claude Opus 5.5) as a development tool. I set the tasks, I made the decisions, and I am responsible for the result.

**How the work went:**

1. Run the original project, find defects and fix the most visible ones.
2. Create a test project for what already exists. Fix the wrong sort order through a failing test.
3. Move the trades into a separate store that is ready for parallel requests.
4. Write tests for the new endpoints and make sure they fail.
5. Implement the endpoints one at a time: get, create, close.
6. Build the page in the same order: tests first, then the list, the form, closing and the auto-refresh.
7. Check everything in a browser.
8. Review the code and its security: once early on, and once for all changes before the PR.

**My part:**

- **Process.** I decided the order of the steps, where each one ends and what goes into a commit.
- **Approach.** Tests first, then the implementation.
- **Technical decisions.** I went through the options and chose between them: `lock` or `ConcurrentDictionary`, the folder structure, no cache for trades, how to close a trade once there is a database.
- **Behaviour of the page.** The auto-refresh with a switch, the placeholder while loading, a custom confirmation dialog, clear error messages.
- **Checking.** I ran the application, looked at the result and sent back what I was not happy with.

**What the AI did:**

- analysed the original code and looked for defects;
- wrote the code, the tests and the commit messages following my instructions;
- compared options and ran benchmarks;
- reviewed the code and its security with separate agents. I decided which findings to fix.

## The original exercise

<details>
<summary>The text of the exercise, unchanged</summary>

We expect this exercise will take you between 2 and 3 hours.

Upload this original code to your own Git repo, and create a PR which attempts to implement the following:

- GET `/api/trades/{id}`, POST `/api/trades`, PATCH `/api/trades/{id}/close`.
- Validate positive quantity/price, required symbol, Buy/Sell; return 400/404/409 as appropriate.
- React trade list, create form and close action; loading/error states.
- Note any existing defects you find, what you changed and why, and anything left unfinished.

**Note:** This code was created with a deliberate lack of quality; not every existing choice is necessarily correct.

Try to implement the functionality according to principles that you regard important, and document any notable decisions you've made in this README. If you wanted to do additional things, but didn't have enough time, please also document this.

No database or authentication required. AI tools are permitted with disclosure in the README. Prioritize correctness and clear engineering decisions.

Please return your working solution within 48 hours of receiving it. We will then review the PR, and may invite you to a technical interview in which we'll discuss your solution as well as a few other technical topics.

Your PR should ideally have multiple commits, which show how you have broken down the work into smaller steps, and give us more understanding of your thought process.

</details>
