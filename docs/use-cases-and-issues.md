# Use cases and known issues

Status as of 2026-12-25. Use-case names and IDs follow [ARCHITECTURE.md](../ARCHITECTURE.md), including its duplicate IDs (UC-019 and UC-020).

## Use cases

### Implemented

| Use case | API | Interface | Missing |
|---|---|---|---|
| UC-002 Search Movies by Title | `GET /movies/search/title?title=` | Search bar, "Title" option | Pagination, results page |
| UC-002 Search Movies by Overview | `GET /movies/search/overview?overview=` | Search bar, "Overview" option | Pagination, results page |
| UC-002 Search Movies by ID | `GET /movies/search/id?id=` | None | Returns 200 with `movie: null` when nothing matches, not 404 |

All three run through `VisitorController`, an Interactor and a Presenter.

### Not implemented

| Actor | Use cases |
|---|---|
| Shared | UC-003 View Popular Movies, UC-004 View Movie Details, UC-005 View Movie Reviews, UC-009 View Public Profile, UC-010 View Watchlist, UC-015 View Personal Reviews |
| Visitor | UC-001 Browse Generic Movies, UC-006 Register New Account, UC-007 Authenticate User |
| Registered user | UC-001 Browse Personalized Movies, UC-008 View Own Profile, UC-011 Add Movie to Watchlist, UC-012 Remove Movie from Watchlist, UC-016 Create or Update Review, UC-017 Logout, UC-018 Retrieve / Refresh Token, UC-019 Delete Review, UC-019 Update Own User Profile, UC-020 Create or Update Own Rating, UC-020 Mark as Favorite |

`RegisteredUserController` and `AuthenticationController` exist but have no actions.

## Movie repositories

`Program.cs` chooses the implementation of `IMovieRepository`.

| Implementation | State |
|---|---|
| `MovieCsvInMemoryRepository` | Working, used by default. Loads the CSV on the first search. Set `MOVIE_CSV_PATH` to the file. |
| `MovieRepository` | Working. Reads `C:\Data\movies.json`, or four built-in movies if that file is missing. |
| `MovieCsvInDiskRepository` | Not working: every search throws `NotImplementedException`. |
| `ElasticsearchService` | Title and overview searches throw `NotImplementedException`. |

## Known issues

### Backend

1. **No pagination.** A search returns every match. With the 249,183-movie dataset, the title search "the" returns 66,120 movies (28 MB). The interface shows only the first 5.
2. **The on-disk CSV and Elasticsearch searches are not implemented** (see the table above).
3. **Movies without a release date are skipped** by both CSV repositories: 5,358 in the same dataset.
4. **The Elasticsearch import can report success when the server is down.** `IndexBatchAsync` checks `response.Errors` but not `response.IsValidResponse`.
5. **Posters and cast are not returned**, although the dataset has `poster_path` and `cast` columns. Cards show a blank poster.
6. **The code does not yet follow the documented structure.** `ARCHITECTURE.md` calls for separate Domain, Application, Infrastructure and API projects, and for "Data Gateway" instead of "Repository". Everything is in one project, and `IWantMovies.Domain/Entities/Movie.cs` is an unused second `Movie`.
7. **The Docker build needs a dataset** at `local-data/movies.csv` in the build context, which is not in the repository.

### Frontend

1. **The API address is hardcoded** to `http://localhost:7176` in `header.ts`. The API likewise allows only `http://localhost:4200`.
2. **No loading indicator** while a search runs.
3. **Cards are not links**, because there is no movie details page.

### Failing tests

| Test | Reason |
|---|---|
| `SearchByOverview_CsvRepository_ReturnsMatrix` | On-disk CSV search is not implemented |
| `SearchByOverview_ElasticsearchRepository_ReturnsMatrix` | Elasticsearch search is not implemented; it also needs a server on `localhost:9200` |
| `App > should render title` (`app.spec.ts`) | Still expects the Angular starter heading |

## Related GitHub issues

None of these is complete yet.

| Issue | Done | Remaining |
|---|---|---|
| #15 BE-011 Movie Search | Partial, case-insensitive title search | Pagination; the issue asks for `/api/movies/search?q=` |
| #14 BE-010 Movie Details | Lookup by ID | `/api/movies/{id}`, 404, credits, ratings |
| #8 FE-001 Initialize Frontend | Angular app, HTTP client | Environments, routes |
| #10 FE-003 Global Navigation | Header, search, responsive layout | Profile and authentication links |
| #18 FE-005 Movie Card | Title, year, missing-poster fallback | Real posters, rating, link to details |
| #20 FE-007 Search Interface | Input, submission, matches, empty state | Loading state, results page |
| #61 BE-043 Unit Tests | Search by Overview interactor | Other interactors |
| #62 BE-044 Integration Tests | Search by Overview endpoint | Other endpoints, the failing tests above |

#2 duplicates #18. #1 duplicates #4, which is closed.
