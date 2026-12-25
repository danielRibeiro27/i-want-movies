import { DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';

export interface Movie {
  id: number;
  title: string;
  releaseDate: string | null;
  genres: string;
  overview: string;
  // Not returned by the API yet; the card shows a blank poster until it is.
  posterUrl?: string | null;
}

@Component({
  imports: [DatePipe],
  selector: 'app-movie-card',
  templateUrl: './movie-card.html',
})
export class MovieCard {
  readonly movie = input.required<Movie>();
}
