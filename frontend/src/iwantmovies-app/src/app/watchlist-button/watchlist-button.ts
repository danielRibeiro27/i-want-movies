import { HttpClient } from '@angular/common/http';
import { Component, inject, input, linkedSignal } from '@angular/core';

@Component({
  selector: 'app-watchlist-button',
  templateUrl: './watchlist-button.html',
})
export class WatchlistButton {
  private readonly http = inject(HttpClient);

  readonly movieId = input.required<number | null>();
  readonly count = input.required<string>();

  protected readonly added = linkedSignal({ source: this.movieId, computation: () => false });

  protected toggleWatchlist(): void {
    const url = `http://localhost:7176/me/watchlist/${this.movieId()}`;
    const request = this.added() ? this.http.delete(url) : this.http.post(url, null);
    request.subscribe(() => this.added.update((added) => !added));
  }
}
