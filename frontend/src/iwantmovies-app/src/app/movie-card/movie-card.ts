import { DatePipe } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { Movie } from '../movie';

const POSTER_BASE_URL = 'https://image.tmdb.org/t/p/w342';

@Component({
  imports: [DatePipe],
  selector: 'app-movie-card',
  templateUrl: './movie-card.html',
})
export class MovieCard {
  readonly movie = input.required<Movie>();

  private readonly router = inject(Router);

  protected readonly posterUrl = computed(() => {
    const path = this.movie().posterPath;
    return path ? `${POSTER_BASE_URL}${path}` : null;
  });

  protected openDetails(): void {
    this.router.navigate(['/movies', this.movie().id]);
  }
}
