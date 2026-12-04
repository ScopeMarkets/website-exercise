# Trade Management Dashboard

## The exercise:

**Timebox: 2 hours.** Submit a GitHub PR which attempts to implement the following:

- GET `/api/trades/{id}`, POST `/api/trades`, PATCH `/api/trades/{id}/close`.
- Validate positive quantity/price, required symbol, Buy/Sell; return 400/404/409 as appropriate.
- React trade list, create form and close action; loading/error states.
- Note any existing defects you find, what you changed and why, and anything left unfinished.

 **Note:** This code was created with a deliberate lack of quality; not every existing choice is necessarily correct.

Try to implement the functionality according to principles that you regard important. If you don't have time to do this fully, feel free to document some additional things you would want to do in this README file.

No database or authentication required. AI tools are permitted with disclosure in the README. Prioritize correctness and clear engineering decisions.

# Setup Info

## Requirements
- .NET 8 SDK
- Node.js 20.19+ or 22.12+ (Node 24 also works)

## Run locally
Terminal 1:
```sh
cd api
 dotnet run --launch-profile TradeApi
```
Terminal 2:
```sh
cd web
npm install
npm run dev
```
Open http://localhost:5173. The Vite dev server proxies `/api` to http://localhost:5050. API data is held in memory and resets on restart. No database, credentials or external services are needed.

## Build
```sh
cd web && npm run build
cd ../api && dotnet build
```

The backend deliberately targets .NET 8 and uses no NuGet packages beyond the .NET framework.
