import { HttpClient } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { catchError, of, switchMap, tap } from 'rxjs';
import { FavoriteButton } from '../favorite-button/favorite-button';
import { Movie } from '../movie';
import { UserReviews } from '../user-reviews/user-reviews';
import { WatchlistButton } from '../watchlist-button/watchlist-button';

const POSTER_BASE_URL = 'https://image.tmdb.org/t/p/w500';
const MISSING = '--';

interface SearchByIdResponse {
  result: { movie: Movie | null };
}

// Shown until the movie loads, and for the fields the API does not have yet.
const PLACEHOLDERS = {
  id: null as number | null,
  title: 'Movie title',
  year: 'Year',
  classification: 'Classification',
  length: '--h --m',
  trailerImageUrl: null as string | null,
  trailerLength: '-:--',
  posterUrl: null as string | null,
  tags: ['Tag 1', 'Tag 2', 'Tag 3'],
  bio: 'Short bio placeholder.',
  overview: 'Full overview placeholder. The complete movie overview will be shown here.',
  rating: '-',
  ratingCount: MISSING,
  directors: ['Director 1', 'Director 2'],
  writers: ['Writer 1', 'Writer 2'],
  stars: ['Star 1', 'Star 2', 'Star 3'],
  watchlistCount: MISSING,
};

@Component({
  imports: [FavoriteButton, UserReviews, WatchlistButton],
  selector: 'app-movie-details',
  templateUrl: './movie-details.html',
})
export class MovieDetails {
  private readonly http = inject(HttpClient);
  private readonly loaded = signal<Movie | null>(null);

  protected readonly expanded = signal(false);
  protected readonly reviewCount = signal<number | null>(null);

  protected readonly movie = computed(() => {
    const movie = this.loaded();
    return movie ? { ...PLACEHOLDERS, ...toView(movie) } : PLACEHOLDERS;
  });

  constructor() {
    // Angular reuses this component between movies, so follow the id instead of reading it once.
    inject(ActivatedRoute)
      .paramMap.pipe(
        tap(() => {
          this.loaded.set(null);
          this.expanded.set(false);
        }),
        switchMap((params) =>
          this.http
            .get<SearchByIdResponse>('http://localhost:7176/movies/search/id', {
              params: { id: params.get('id') ?? '' },
            })
            .pipe(catchError(() => of(null))),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((response) => this.loaded.set(response?.result.movie ?? null));
  }
}

function toView(movie: Movie) {
  const overview = movie.overview || MISSING;
  return {
    id: movie.id,
    title: movie.title,
    year: movie.releaseDate?.slice(0, 4) ?? MISSING,
    classification: movie.classification ?? MISSING,
    length: movie.lengthInMinutes ? formatLength(movie.lengthInMinutes) : PLACEHOLDERS.length,
    posterUrl: movie.posterPath ? `${POSTER_BASE_URL}${movie.posterPath}` : null,
    tags: listOrMissing(movie.tags),
    bio: movie.bio ?? overview,
    overview,
    directors: listOrMissing(movie.directors),
    writers: listOrMissing(movie.writers),
    rating: movie.rating?.toFixed(1) ?? PLACEHOLDERS.rating,
    ratingCount: movie.ratingCount ? formatCount(movie.ratingCount) : MISSING,
  };
}

function listOrMissing(values: string[]): string[] {
  return values.length ? values : [MISSING];
}

function formatLength(minutes: number): string {
  const hours = Math.floor(minutes / 60);
  return hours ? `${hours}h ${minutes % 60}m` : `${minutes}m`;
}

function formatCount(count: number): string {
  return new Intl.NumberFormat('en', { notation: 'compact', maximumFractionDigits: 1 }).format(count);
}
