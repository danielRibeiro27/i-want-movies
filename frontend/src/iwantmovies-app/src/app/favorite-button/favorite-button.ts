import { Component, input } from '@angular/core';

@Component({
  selector: 'app-favorite-button',
  templateUrl: './favorite-button.html',
})
export class FavoriteButton {
  readonly movieId = input.required<number | null>();

  protected toggleFavorite(): void {
    // Not implemented yet.
  }
}
