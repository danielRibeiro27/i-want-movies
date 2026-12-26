export interface Review {
  id: number;
  userName: string;
  title: string;
  content: string;
  rating: number | null;
  createdAt: string;
  updatedAt: string;
}

export interface MovieReviewsResponse {
  results: { reviews: Review[]; totalCount: number };
}

export interface OwnMovieReviewResponse {
  result: { review: Review | null };
}
