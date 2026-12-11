# QuickBuy demo

The demo is split into an Angular storefront for Vercel and a read-only ASP.NET Core API. The API uses the domain and repository projects; the original web application remains in `QuickBuy.Web`.

## Run locally

1. From this directory, run `dotnet run --project QuickBuy.Api`. Development uses a local SQLite file and needs no database server.
2. In `QuickBuy.Storefront`, use Node.js 24.15+ and run `npm install`, then `npm start`.
3. Open `http://localhost:4200`. The local API base URL is in `QuickBuy.Storefront/public/runtime-config.json`.

Development enables `Demo:InitializeDatabase`, which creates the schema with `EnsureCreated` and inserts an illustrative catalog when empty. Use a new SQLite database: this does not update an existing schema. The API only exposes `GET /api/Produto`; checkout and payments are intentionally disabled.

## Deploy

- **Vercel:** set the project root to `QuickBuy.Storefront` and add `API_BASE_URL` with the HTTPS base URL of the deployed API, without `/api`.
- The API and database need an independently chosen hosting provider. Configure `Database__Provider`, `ConnectionStrings__QuickBuy` and the exact Vercel origin in `Cors__AllowedOrigins__0`. Never commit credentials.
- **Railway demo:** use the repository root and its Dockerfile. For disposable demo data, set `Database__Provider=Sqlite`, `ConnectionStrings__QuickBuy=Data Source=/tmp/quickbuy-demo.db`, `Demo__InitializeDatabase=true` and `Cors__AllowedOrigins__0` to the exact HTTPS Vercel origin. The local database can be deleted whenever the service restarts; it is recreated with sample data. This configuration is not for persistent or production data.

Automatic schema creation and demo data are disabled outside Development unless explicitly enabled. `EnsureCreated` is only suitable for a disposable demo database; a tested, versioned migration strategy is required before deploying or upgrading a persistent database. The legacy `netstandard2.0` repository dependencies include known vulnerabilities and must not be used in production without remediation.
