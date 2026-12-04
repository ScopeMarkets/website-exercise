# Trade Management Dashboard

We expect this exercise will take you between 2 and 3 hours. 

## The exercise:

Upload this original code to your own Git repo, and create a PR  which attempts to implement the following:

- GET `/api/trades/{id}`, POST `/api/trades`, PATCH `/api/trades/{id}/close`.
- Validate positive quantity/price, required symbol, Buy/Sell; return 400/404/409 as appropriate.
- React trade list, create form and close action; loading/error states.
- Note any existing defects you find, what you changed and why, and anything left unfinished.

 **Note:** This code was created with a deliberate lack of quality; not every existing choice is necessarily correct.

Try to implement the functionality according to principles that you regard important, and document any notable decisions you've made in this README. If you wanted to do additional things, but didn't have enough time, please also document this.

No database or authentication required. AI tools are permitted with disclosure in the README. Prioritize correctness and clear engineering decisions.

Please return your working solution within 48 hours of receiving it. We will then review the PR, and may invite you to a technical interview in which we'll discuss your solution as well as a few other technical topics.

Your PR should ideally have multiple commits, which show how you have broken down the work into smaller steps, and give us more understanding of your thought process.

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
