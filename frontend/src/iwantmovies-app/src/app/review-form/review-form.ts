import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, ElementRef, inject, input, output, signal, viewChild } from '@angular/core';
import { Observable, Subscription } from 'rxjs';
import { OwnMovieReviewResponse, Review } from '../review';

const API_URL = 'http://localhost:7176/me/reviews';

@Component({
  selector: 'app-review-form',
  templateUrl: './review-form.html',
})
export class ReviewForm {
  private readonly http = inject(HttpClient);
  private readonly dialog = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');
  private request?: Subscription;

  readonly movieId = input.required<number | null>();
  /** Emits a message for the user after the review was saved or deleted. */
  readonly changed = output<string>();

  protected readonly scores = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
  protected readonly maxTitleLength = 100;
  protected readonly maxContentLength = 5000;

  protected readonly saved = signal<Review | null>(null);
  protected readonly rating = signal(0);
  protected readonly title = signal('');
  protected readonly content = signal('');

  protected readonly loading = signal(false);
  protected readonly sending = signal(false);
  protected readonly submitted = signal(false);
  protected readonly confirmingDelete = signal(false);
  protected readonly error = signal('');

  protected readonly ratingError = computed(() =>
    this.submitted() && !this.rating() ? 'Choose a rating from 1 to 10.' : '',
  );
  protected readonly titleError = computed(() =>
    this.submitted() && !this.title().trim() ? 'Write a title.' : '',
  );
  protected readonly contentError = computed(() =>
    this.submitted() && !this.content().trim() ? 'Write your review.' : '',
  );

  open(): void {
    const movieId = this.movieId();
    if (movieId === null) {
      return;
    }

    this.fill(null);
    this.error.set('');
    this.submitted.set(false);
    this.confirmingDelete.set(false);
    this.loading.set(true);
    this.dialog().nativeElement.showModal();

    this.request = this.http.get<OwnMovieReviewResponse>(`${API_URL}/${movieId}`).subscribe({
      next: ({ result }) => {
        this.fill(result.review);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(describe(error, 'Your review could not be loaded. Close this and try again.'));
      },
    });
  }

  protected close(): void {
    this.dialog().nativeElement.close();
  }

  // Also runs when the browser closes the dialog with Escape.
  protected onClosed(): void {
    if (!this.sending()) {
      this.request?.unsubscribe();
    }
  }

  protected save(event: Event): void {
    event.preventDefault();
    this.submitted.set(true);
    if (this.ratingError() || this.titleError() || this.contentError()) {
      return;
    }

    const review = { title: this.title(), content: this.content(), rating: this.rating() };
    this.send(
      this.http.put(`${API_URL}/${this.movieId()}`, review),
      'Your review was saved.',
      'Your review could not be saved. Please try again.',
    );
  }

  protected delete(reviewId: number): void {
    this.send(
      this.http.delete(`${API_URL}/${reviewId}`),
      'Your review was deleted.',
      'Your review could not be deleted. Please try again.',
    );
  }

  private send(request: Observable<unknown>, success: string, failure: string): void {
    this.error.set('');
    this.sending.set(true);
    request.subscribe({
      next: () => {
        this.sending.set(false);
        this.close();
        this.changed.emit(success);
      },
      error: (error: HttpErrorResponse) => {
        this.sending.set(false);
        this.error.set(describe(error, failure));
      },
    });
  }

  private fill(review: Review | null): void {
    this.saved.set(review);
    this.rating.set(review?.rating ?? 0);
    this.title.set(review?.title ?? '');
    this.content.set(review?.content ?? '');
  }
}

function describe(error: HttpErrorResponse, fallback: string): string {
  return error.status === 401 ? 'You need to log in to review movies.' : fallback;
}
