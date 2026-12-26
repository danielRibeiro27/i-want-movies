import { Component, input } from '@angular/core';

@Component({
  selector: 'app-review-button',
  templateUrl: './review-button.html',
})
export class ReviewButton {
  readonly movieId = input.required<number | null>();

  protected openReview(): void {
    // Not implemented yet.
  }
}
