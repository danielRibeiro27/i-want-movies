import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, DestroyRef, effect, inject, input, output, signal, untracked } from '@angular/core';
import { Subscription } from 'rxjs';
import { MovieReviewsResponse, Review } from '../review';
import { ReviewButton } from '../review-button/review-button';

const PAGE_SIZE = 10;

@Component({
  imports: [DatePipe, ReviewButton],
  selector: 'app-user-reviews',
  templateUrl: './user-reviews.html',
})
export class UserReviews {
  private readonly http = inject(HttpClient);
  private request?: Subscription;
  private page = 0;

  readonly movieId = input.required<number | null>();
  readonly rating = input.required<string>();
  readonly ratingCount = input.required<string>();
  /** The number of reviews, or null while it is unknown. */
  readonly countChange = output<number | null>();

  protected readonly reviews = signal<Review[]>([]);
  protected readonly totalCount = signal<number | null>(null);
  protected readonly loading = signal(false);
  protected readonly failed = signal(false);
  protected readonly message = signal('');
  protected readonly expandedIds = signal<ReadonlySet<number>>(new Set());

  // Placeholders only: there is no data for these yet.
  // Bar height, in percent, for each score from 1 to 10.
  protected readonly distribution = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

  protected readonly summary = 'Review summary placeholder.';

  protected readonly themes = ['Theme 1', 'Theme 2', 'Theme 3', 'Theme 4'];

  constructor() {
    effect(() => {
      this.movieId();
      untracked(() => {
        this.setCount(null);
        this.reload('');
      });
    });
    inject(DestroyRef).onDestroy(() => this.request?.unsubscribe());
  }

  protected reload(message: string): void {
    this.message.set(message);
    this.reviews.set([]);
    this.expandedIds.set(new Set());
    this.page = 0;
    this.loadNextPage();
  }

  protected loadNextPage(): void {
    // Drop any request still in flight so it cannot add reviews of another movie.
    this.request?.unsubscribe();
    this.failed.set(false);

    const movieId = this.movieId();
    this.loading.set(movieId !== null);
    if (movieId === null) {
      return;
    }

    this.request = this.http
      .get<MovieReviewsResponse>(`http://localhost:7176/movies/${movieId}/reviews`, {
        params: { pageNumber: this.page + 1, pageSize: PAGE_SIZE },
      })
      .subscribe({
        next: ({ results }) => {
          this.page++;
          // A review written meanwhile shifts the pages, so skip the ones already shown.
          this.reviews.update((shown) => [
            ...shown,
            ...results.reviews.filter((review) => !shown.some(({ id }) => id === review.id)),
          ]);
          this.setCount(results.totalCount);
          this.loading.set(false);
        },
        error: () => {
          this.failed.set(true);
          this.loading.set(false);
        },
      });
  }

  protected isLong(content: string): boolean {
    return content.length > 140 || content.split('\n').length > 3;
  }

  protected toggle(id: number): void {
    this.expandedIds.update((ids) => {
      const next = new Set(ids);
      if (!next.delete(id)) {
        next.add(id);
      }
      return next;
    });
  }

  private setCount(count: number | null): void {
    this.totalCount.set(count);
    this.countChange.emit(count);
  }
}
