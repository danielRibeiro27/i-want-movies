export interface Movie {
  id: number;
  title: string;
  releaseDate: string | null;
  genres: string;
  overview: string;
  posterPath: string | null;
  bio: string | null;
  classification: string | null;
  lengthInMinutes: number | null;
  tags: string[];
  directors: string[];
  writers: string[];
  rating: number | null;
  ratingCount: number | null;
}
