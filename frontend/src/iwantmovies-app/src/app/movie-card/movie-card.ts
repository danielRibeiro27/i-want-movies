import { DatePipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { Movie } from '../movie';

const POSTER_BASE_URL = 'https://image.tmdb.org/t/p/w342';

@Component({
  imports: [DatePipe],
  selector: 'app-movie-card',
  templateUrl: './movie-card.html',
})
export class MovieCard {
  readonly movie = input.required<Movie>();

  protected readonly posterUrl = computed(() => {
    const path = this.movie().posterPath;
    return path ? `${POSTER_BASE_URL}${path}` : null;
  });
}
