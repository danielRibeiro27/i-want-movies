# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Layout

- `backend/iwantmovies-api/` — ASP.NET Core minimal API (.NET 10, `RootNamespace` `IWantMovies.Api`). All endpoints are defined inline in `Program.cs`.
- `frontend/` — empty placeholder.
- There is no test project and no linter configuration.

## Commands

Run from `backend/iwantmovies-api/`:

```bash
dotnet build
dotnet run --launch-profile http        # http://localhost:7176, OpenAPI at /openapi/v1.json (Development only)
```

The movie dataset (`movies.csv`) is not in the repo. Point to it with `MOVIE_CSV_PATH` (absolute path) before running. Elasticsearch settings come from the `Elasticsearch` section of `appsettings*.json` and can be overridden with env vars such as `Elasticsearch__Url`, `Elasticsearch__IndexName`, `Elasticsearch__ApiKey` (secrets go in env/K8s secrets only, never in versioned files).

## Architecture

- **`IMovieRepository`** (`SearchByTitle`, `SearchByOverview`, `SearchById`) is the single abstraction the endpoints use. Implementations live in `Infrastructure/`:
  - `MovieCsvRepository` — re-reads and parses the whole CSV on every request (slow; kept as the baseline). **Currently the one registered in DI.**
  - `ElasticsearchService` — implements both `IMovieRepository` and `IHostedService`. On startup it bulk-imports the CSV into the index (batches of 500) unless the index already exists; `Elasticsearch:ResetIndexOnStartup=true` drops and reimports. Its DI registration is commented out in `Program.cs` — to switch, register it as a singleton and expose the *same instance* as both `IMovieRepository` and the hosted service (the commented block shows how).
  - `MovieRepository` — legacy in-memory/JSON implementation with a hardcoded Windows path.
- **CSV parsing** is duplicated in `MovieCsvRepository` and `ElasticsearchService`: a naive quote-toggling split, expecting ≥16 columns with id=0, title=1, release date=5, overview=12, genres=15.
- **Elasticsearch client** is built in `CreateElasticsearchClient` (`Program.cs`): basic auth from `Username`/`Password`; for `https` URLs it requires `CertificateAuthorityPem` and pins the CA by SHA-256 fingerprint.
- **`IExecutionLogger` / `FileExecutionLogger`** append `operation=... elapsed_ms=...` lines to `execution.log` in the app base directory; search endpoints wrap calls in a stopwatch for this. The latency comparison in `backend/iwantmovies-api/README.md` comes from these logs.

## Known inconsistencies

- An in-progress refactor moved `Services/` to `Infrastructure/` (namespace `IWantMovies.Api.Infrastructure`, interfaces under `Infrastructure/Interfaces/`). Check that `Program.cs` usings and each file's `using` directives match before assuming the project builds.
- The root `README.md` and the `Dockerfile` reference paths that do not exist here (`src/`, `local-data/`, `docs/local-development.md`, `docs/kubernetes.md`, Helm `values-*.yaml`). The Dockerfile expects a build context containing `src/` and `local-data/movies.csv`.
- `MovieCsvRepository` defaults to `/local-data/movies.csv` (absolute) while `ElasticsearchService` defaults to `local-data/movies.csv` (relative, searched up parent directories).
- Parts of the docs and error messages are in Portuguese.
