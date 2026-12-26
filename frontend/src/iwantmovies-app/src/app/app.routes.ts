import { Routes } from '@angular/router';
import { Homepage } from './homepage/homepage';
import { MovieDetails } from './movie-details/movie-details';

export const routes: Routes = [
  { path: '', component: Homepage },
  { path: 'movies/:id', component: MovieDetails },
];
