import { Component, input } from '@angular/core';

@Component({
  selector: 'app-watchlist-button',
  templateUrl: './watchlist-button.html',
})
export class WatchlistButton {
  readonly movieId = input.required<number | null>();
  readonly count = input.required<string>();

  protected toggleWatchlist(): void {
    // Not implemented yet.
  }
}
