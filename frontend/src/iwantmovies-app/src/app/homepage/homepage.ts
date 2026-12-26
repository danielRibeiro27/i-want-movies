import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Movie } from '../movie';
import { MovieCard } from '../movie-card/movie-card';

const POSTER_BASE_URL = 'https://image.tmdb.org/t/p/w342';
const RANDOM_MOVIES_URL = 'http://localhost:7176/movies/random?count=10';

interface RandomMoviesResponse {
  results: { movies: Movie[] };
}

@Component({
  imports: [MovieCard, RouterLink],
  selector: 'app-homepage',
  templateUrl: './homepage.html',
})
export class Homepage {
  private readonly http = inject(HttpClient);

  protected readonly carouselMovies = signal<Movie[]>([]);
  protected readonly topPicks = signal<Movie[]>([]);
  protected readonly failed = signal(false);

  // Placeholders: these lists are not in the database yet.
  protected readonly featuredLists = ['Placeholder list 1', 'Placeholder list 2'];

  constructor() {
    this.http.get<RandomMoviesResponse>(RANDOM_MOVIES_URL).subscribe({
      next: ({ results }) => this.carouselMovies.set(results.movies),
      error: () => this.failed.set(true),
    });
    this.http.get<RandomMoviesResponse>(RANDOM_MOVIES_URL).subscribe({
      next: ({ results }) => this.topPicks.set(results.movies),
      error: () => this.failed.set(true),
    });
  }

  protected posterUrl(movie: Movie): string | null {
    return movie.posterPath ? `${POSTER_BASE_URL}${movie.posterPath}` : null;
  }
}
