# SYSTEM_DESIGN.md

## 1. System design

The backend uses **Clean Architecture** with a use-case-oriented Application layer.

- **Domain:** domain entities and business rules. Independent of frameworks and infrastructure.
- **Application:** one Interactor per concrete use case, its input/output contracts, Presenters, and Data Gateway abstractions.
- **Infrastructure:** concrete Data Gateway implementations and persistence-specific code.
- **API:** the three controllers and HTTP-specific concerns. Controllers invoke Interactors; they do not contain business rules or access the database directly.
- **Frontend:** Angular, maintained separately from the .NET backend.

Dependencies point inward. Interactors depend on Data Gateway abstractions, not infrastructure implementations.

### 1.1 Terminology

Use these names consistently:
- `Controller`
- `Interactor`
- `Presenter`
- `Input Port`
- `Output Port`
- `Data Gateway`
- `Domain Entity`

Use **Data Gateway**, not Repository. Avoid alternative names such as Handler, Manager, or UseCaseService unless explicitly agreed.

### 1.2 Actors

1. Visitor
2. Registered user

## 2. Controller organization

There must be **exactly three controllers**:

1. `VisitorController`
2. `RegisteredUserController`
3. `AuthenticationController`

Do not add controllers grouped by HTTP resource or domain entity, such as `MovieController`, `WatchlistController`, `ReviewController`, `RatingController`, or `UserController`.

### 2.1 VisitorController

Owns visitor-specific use cases and shared public use cases available to visitors.

### 2.2 RegisteredUserController

Owns registered-user-specific use cases and shared use cases available to authenticated users. Controller ownership is based on actor/capability, not on which entities or gateways a use case accesses.

### 2.3 AuthenticationController

Owns registration, login/authentication, logout, and token retrieval/refresh.

### 2.4 Shared use cases

A shared use case has one Interactor and one Presenter. Both `VisitorController` and `RegisteredUserController` may invoke that same use-case boundary when authorized. Route URLs may be resource-oriented; that does not require resource-oriented controller classes.

## 3. Use-case inventory

Use descriptive names in code. The original use-case diagram contains duplicate numeric IDs; do not silently renumber them.

### 3.1 Shared use cases

| Original ID | Use case |
|---|---|
| UC-002 specialization | Search Movies by Overview |
| UC-002 specialization | Search Movies by Title |
| UC-002 specialization | Search Movies by ID |
| UC-003 | View Popular Movies Ordered by Popularity |
| UC-004 | View Movie Details |
| (no original ID) | View Random Movies |
| UC-005 | View Movie Reviews |
| UC-009 | View Public Profile |
| UC-010 | View Watchlist |
| UC-015 | View Personal Reviews |

`UC-002 Search Movies by Filter` is a generalized use case with three specializations: `Search Movies by Overview`, `Search Movies by Title`, and `Search Movies by ID`. It is conceptual; do not create an Interactor for the abstract use case.

### 3.2 Visitor-specific use cases

| Original ID | Use case |
|---|---|
| UC-001 specialization | Browse Generic Movies |
| UC-006 | Register New Account |
| UC-007 | Authenticate User |

`UC-001 Browse Movies and Retrieve Available Movies` is a generalized use case with two specializations: `Browse Generic Movies` (Visitor) and `Browse Personalized Movies` (Registered User). It is conceptual; do not create an Interactor for the abstract use case.

### 3.3 Registered-user-specific use cases

| Original ID | Use case |
|---|---|
| UC-001 specialization | Browse Personalized Movies |
| UC-008 | View Own Profile |
| UC-011 | Add Movie to Watchlist |
| UC-012 | Remove Movie from Watchlist |
| UC-016 | Create or Update Review |
| UC-019 | Delete Review |
| (no original ID) | View Own Movie Review |
| UC-020 | Create or Update Own Rating |
| UC-017 | Logout |
| UC-018 | Retrieve / Refresh Token |
| UC-019 (duplicate) | Update Own User Profile |
| UC-020 (duplicate) | Mark as Favorite |
| (no original ID) | Remove Favorite |

### 3.4 Notes

- `UC-019` is assigned to both **Delete Review** and **Update Own User Profile** in the source diagram.
- `UC-020` is assigned to both **Create or Update Own Rating** and **Mark as Favorite** in the source diagram.
- Do not renumber these IDs without approval. Use descriptive names in implementation.
- `UC-010 View Watchlist` is marked shared, but its public visibility rules are not defined.
- `UC-015 View Personal Reviews` is marked shared, although “personal” may imply authentication. Clarify its intended access before implementing authorization.

### 3.5 Interactor and Presenter convention

Each concrete use case has:
- One use-case-specific Interactor.
- An input contract and an output contract.
- One use-case-specific Presenter.
- The Data Gateway abstractions it requires.

Shared use cases do not get duplicated Interactors or Presenters for each controller. A use case may use multiple Data Gateways.

## 4. Data Gateways

| Data Gateway abstraction | Domain entity |
|---|---|
| `IMovieDataGateway` | `Movie` |
| `IUserDataGateway` | `User` |
| `IWatchlistDataGateway` | `Watchlist` |
| `IRatingDataGateway` | `Rating` |
| `IReviewDataGateway` | `Review` |
| `IFavoriteDataGateway` | `Favorite` |

Data Gateway interfaces belong in the inner layer that needs them; concrete implementations belong in Infrastructure.

These are conceptual boundaries, not a finalized database schema. A use case may depend on multiple gateways, and a gateway may expose multiple operations. `Favorite` is a separate entity from `Watchlist`. Do not assume database relationships, keys, constraints, or ORM mappings that have not been agreed.


## 5. Use-case contracts

Define one input and one output contract for each concrete use case. Keep contracts limited to the fields below; add fields only when a requirement needs them. IDs are illustrative identifiers, not a finalized persistence design. `page` and `pageSize` are used only where a result can be a list.

| Use case | Input contract | Output contract |
|---|---|---|
| Browse Generic Movies | `page`, `pageSize` | `movies`, `totalCount` |
| Browse Personalized Movies | `userId`, `page`, `pageSize` | `movies`, `totalCount` |
| Search Movies by Overview | `overview`, `page`, `pageSize` | `movies`, `totalCount` |
| Search Movies by Title | `title`, `page`, `pageSize` | `movies`, `totalCount` |
| Search Movies by ID | `movieId` | `movie` |
| View Popular Movies Ordered by Popularity | `page`, `pageSize` | `movies`, `totalCount` |
| View Movie Details | `movieId` | `movie` |
| View Movie Reviews | `movieId`, `page`, `pageSize` | `reviews`, `totalCount` |
| View Random Movies | `count` | `movies` |
| Register New Account | `name`, `email`, `password` | `userId` |
| Authenticate User | `email`, `password` | `accessToken`, `refreshToken` |
| View Own Profile | `userId` | `profile` |
| View Public Profile | `userId` | `profile` |
| Add Movie to Watchlist | `userId`, `movieId` | `watchlistEntryId` |
| Remove Movie from Watchlist | `userId`, `movieId` | `success` |
| View Watchlist | `userId`, `page`, `pageSize` | `movies`, `totalCount` |
| Create or Update Review | `userId`, `movieId`, `title`, `content`, `rating` | `reviewId` |
| Delete Review | `userId`, `reviewId` | `success` |
| View Own Movie Review | `userId`, `movieId` | `review` |
| Create or Update Own Rating | `userId`, `movieId`, `value` | `ratingId` |
| Update Own User Profile | `userId`, `name` | `profile` |
| Mark as Favorite | `userId`, `movieId` | `favoriteId` |
| Remove Favorite | `userId`, `movieId` | `success` |
| Logout | `userId`, `refreshToken` | `success` |
| Retrieve / Refresh Token | `refreshToken` | `accessToken`, `refreshToken` |
| View Personal Reviews | `userId`, `page`, `pageSize` | `reviews`, `totalCount` |

Notes:
- `userId` may come from the authenticated identity rather than request data; it is shown here to make the use-case contract explicit, not to imply that clients may choose another user's ID.
- `filters`, `profile`, `movie`, `movies`, and `reviews` are contract types to be defined when their exact fields are needed. Do not expand them speculatively.
- Token fields reflect the current use-case names only. Token format, refresh-token rotation, and logout semantics remain undecided.
- `View Watchlist` and `View Personal Reviews` access rules remain unresolved as noted above.
- `Favorite` is independent of `Watchlist`: a movie can be a favorite without being in the watchlist.

## 6. Domain entity contracts

These are the minimal conceptual fields for each entity. They are not final database schemas; types, relationships, validation rules, and persistence details can be defined during implementation.

| Entity | Minimal fields |
|---|---|
| `Movie` | `id`, `title`, `releaseDate`, `overview` |
| `User` | `id`, `name`, `email`, `passwordHash` |
| `Watchlist` | `id`, `userId`, `movieId`, `addedAt` |
| `Rating` | `id`, `userId`, `movieId`, `value` |
| `Review` | `id`, `userId`, `movieId`, `title`, `content`, `createdAt`, `updatedAt` |
| `Favorite` | `id`, `userId`, `movieId`, `createdAt` |

Do not store a plaintext password. `passwordHash` represents a securely hashed credential, not reversible encryption.

### 6.1 Standarized Positional Values

For positional values like from .CSV it should expect those fields and in the same exact order.

"id,title,vote_average,vote_count,status,release_date,revenue,runtime,budget,imdb_id,original_language,original_title,overview,popularity,tagline,genres,production_companies,production_countries,spoken_languages,cast,director,director_of_photography,writers,producers,music_composer,imdb_rating,imdb_votes,poster_path,keywords,certification_us"

### 6.2 Reviews and ratings

- A user has at most one `Review` and one `Rating` per movie.
- `Rating.value` is a whole number from 1 to 10. `Review.title` has up to 100 characters and `Review.content` up to 5,000; both are required.
- Create or Update Review saves the review and its rating together. Delete Review keeps the rating.
- Each item in `reviews` has `id`, `userName`, `title`, `content`, `rating` (null when there is none), `createdAt` and `updatedAt`, newest first.

## 7. FOlder strucutre

IMDB-Clone/
├── src/
│   ├── IMDBClone.Domain/
│   │   └── Entities/
│   │       ├── Movie.cs
│   │       ├── User.cs
│   │       ├── Watchlist.cs
│   │       ├── Review.cs
│   │       ├── Rating.cs
│   │       └── Favorite.cs
│   │
│   ├── IMDBClone.Application/
│   │   ├── UseCases/
│   │   │   ├── Visitor/
│   │   │   ├── RegisteredUser/
│   │   │   └── Shared/
│   │   ├── DataGateways/
│   │   └── OutputPorts/
│   │
│   ├── IMDBClone.Infrastructure/
│   │   ├── DataGateways/
│   │   ├── Persistence/
│   │   └── DependencyInjection.cs
│   │
│   └── IMDBClone.API/
│       ├── Controllers/
│       │   ├── VisitorController.cs
│       │   ├── RegisteredUserController.cs
│       │   └── AuthenticationController.cs
│       ├── Presenters/
│       ├── Middleware/
│       └── Program.cs
│
└── tests/
    ├── IMDBClone.Integration
        ├── IMDBCLone.Infrascturecture
        ├── IMDBCLone.API
        ├── etc...


### 7.1 Use-case folder convention

UseCases/
└── Visitor/
    └── ViewMovieDetails/
        ├── ViewMovieDetailsInteractor.cs
        ├── ViewMovieDetailsInput.cs
        ├── ViewMovieDetailsOutput.cs
        └── IViewMovieDetailsOutputPort.cs