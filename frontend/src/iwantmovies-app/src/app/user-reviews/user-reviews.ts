import { Component, input } from '@angular/core';
import { ReviewButton } from '../review-button/review-button';

@Component({
  imports: [ReviewButton],
  selector: 'app-user-reviews',
  templateUrl: './user-reviews.html',
})
export class UserReviews {
  readonly movieId = input.required<number | null>();
  readonly rating = input.required<string>();
  readonly ratingCount = input.required<string>();

  // Placeholders only: nothing below is real review data.
  protected readonly reviewCount = '--';

  // Bar height, in percent, for each score from 1 to 10.
  protected readonly distribution = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

  protected readonly summary = 'Review summary placeholder.';

  protected readonly themes = ['Theme 1', 'Theme 2', 'Theme 3', 'Theme 4'];

  protected readonly reviews = [
    { author: 'User 1', rating: '-', title: 'Review title', text: 'Review text placeholder.' },
    { author: 'User 2', rating: '-', title: 'Review title', text: 'Review text placeholder.' },
    { author: 'User 3', rating: '-', title: 'Review title', text: 'Review text placeholder.' },
  ];
}
