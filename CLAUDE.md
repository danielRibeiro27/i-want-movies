# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Let Problems Surface

The human is learning by building. Problems should appear naturally, so the human can notice them, understand them and decide how to fix them.

- Implement the simplest version that does what was asked, and nothing more.
- Do not add unrequested protections or guarantees, such as transactions, unique constraints, indexes, retries, caching, extra validation or edge-case handling.
- Do not fix a foreseeable problem in advance, even if the fix is small. Telling the human about it afterwards does not make it acceptable.
- If the request cannot be implemented without a design decision, ask first. Give the options without recommending one.
- After implementing, say that unrequested safeguards were left out. Do not list them unless the human asks.
- When the human finds a problem, explain its cause before proposing a fix, and let the human choose.
- Exception: always warn before anything that could lose data, expose private information or create a security hole.

## Layout

- `ARCHITECTURE.md` — the specification: layers, use cases, contracts and naming.
- `backend/src/` — ASP.NET Core API with controllers (.NET 10, `RootNamespace` `IWantMovies.Api`), split into the `IWantMovies.*` layer folders. `iwantmovies-api.csproj` compiles all of them.
- `backend/tests/` — MSTest projects: `IWantMovies.Application.Tests` (interactors, mocked gateways) and `IWantMovies.E2E.Tests`.
- `frontend/src/iwantmovies-app/` — Angular 22 app with Tailwind.
- `docs/use-cases-and-issues.md` — status of use cases and issues.

## Commands

From `backend/`:

```bash
dotnet run --project src/iwantmovies-api.csproj --launch-profile http   # http://localhost:7176, OpenAPI at /openapi/v1.json (Development only)
dotnet test tests/IWantMovies.Application.Tests
dotnet test tests/IWantMovies.E2E.Tests                                 # one test needs Elasticsearch on localhost:9200
dotnet tool restore
dotnet ef migrations add <Name> --project src/iwantmovies-api.csproj -o IWantMovies.Infrastructure/Persistence/Migrations -n IWantMovies.Api.Infrastructure.Migrations
```

From `frontend/src/iwantmovies-app/`: `npm start` (http://localhost:4200), `npm run build`, `npm test`.

The movie dataset (`movies.csv`) is not in the repo. Point to it with `MOVIE_CSV_PATH` (absolute path) before running. Settings come from `appsettings*.json` and can be overridden with env vars such as `ConnectionStrings__Default` or `Elasticsearch__Url` (secrets go in env/K8s secrets only, never in versioned files).

## Architecture

- **Movies** come from the CSV through `IMovieRepository` (`SearchByTitle`, `SearchByOverview`, `SearchById`). Implementations live in `IWantMovies.Infrastructure/`:
  - `MovieCsvInMemoryRepository` — loads the CSV once at startup. **Currently the one registered in DI.**
  - `MovieCsvInDiskRepository` — re-reads and parses the whole CSV on every request. Its `ParseMovie` is shared with the in-memory one.
  - `ElasticsearchService` — implements both `IMovieRepository` and `IHostedService`. On startup it bulk-imports the CSV into the index (batches of 500) unless the index already exists; `Elasticsearch:ResetIndexOnStartup=true` drops and reimports. Its DI registration is commented out in `Program.cs` — to switch, register it as a singleton and expose the *same instance* as both `IMovieRepository` and the hosted service (the commented block shows how).
  - `MovieRepository` — legacy in-memory/JSON implementation with a hardcoded Windows path.
- **Users, reviews, ratings, watchlist and favorites** are in SQLite through EF Core (`Persistence/AppDbContext.cs`) and the `I*DataGateway` interfaces. Migrations are applied at startup in Development only.
- **CSV parsing** is a naive quote-toggling split, duplicated in `MovieCsvInDiskRepository` and `ElasticsearchService`. The column order is in `ARCHITECTURE.md`, section 6.1.
- **Authentication** is a stand-in: `DevelopmentAuthenticationHandler` signs every request in as one fixed user in Development. In other environments, `me/*` endpoints return 401.
- **Elasticsearch client** is built in `CreateElasticsearchClient` (`Program.cs`): basic auth from `Username`/`Password`; for `https` URLs it requires `CertificateAuthorityPem` and pins the CA by SHA-256 fingerprint.
- **`IExecutionLogger` / `FileExecutionLogger`** append `operation=... elapsed_ms=...` lines to `execution.log` in the app base directory; the title and overview searches use it. The latency comparison in `backend/src/README.md` comes from these logs.

## Known inconsistencies

- The root `README.md` references paths that do not exist here (`src/`, `local-data/`, `docs/local-development.md`, `docs/kubernetes.md`). `backend/src/Dockerfile` expects a build context containing `src/` and `local-data/movies.csv`.
- `MovieCsvInDiskRepository` defaults to `/local-data/movies.csv` (absolute) while `ElasticsearchService` defaults to `local-data/movies.csv` (relative, searched up parent directories).
- Parts of the docs and error messages are in Portuguese.
