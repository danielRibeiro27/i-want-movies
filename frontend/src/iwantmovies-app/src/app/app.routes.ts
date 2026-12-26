import { Routes } from '@angular/router';
import { MovieDetails } from './movie-details/movie-details';

export const routes: Routes = [
  { path: 'movies/:id', component: MovieDetails },
];
