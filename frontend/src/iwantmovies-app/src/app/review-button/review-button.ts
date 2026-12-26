import { Component, input, output, viewChild } from '@angular/core';
import { ReviewForm } from '../review-form/review-form';

@Component({
  imports: [ReviewForm],
  selector: 'app-review-button',
  templateUrl: './review-button.html',
})
export class ReviewButton {
  private readonly form = viewChild.required(ReviewForm);

  readonly movieId = input.required<number | null>();
  readonly changed = output<string>();

  protected openReview(): void {
    this.form().open();
  }
}
