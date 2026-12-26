import { HttpClient } from '@angular/common/http';
import { Component, inject, input, linkedSignal } from '@angular/core';

@Component({
  selector: 'app-favorite-button',
  templateUrl: './favorite-button.html',
})
export class FavoriteButton {
  private readonly http = inject(HttpClient);

  readonly movieId = input.required<number | null>();

  protected readonly favorite = linkedSignal({ source: this.movieId, computation: () => false });

  protected toggleFavorite(): void {
    const url = `http://localhost:7176/me/favorites/${this.movieId()}`;
    const request = this.favorite() ? this.http.delete(url) : this.http.post(url, null);
    request.subscribe(() => this.favorite.update((favorite) => !favorite));
  }
}
