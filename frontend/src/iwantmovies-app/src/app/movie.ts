export interface Movie {
  id: number;
  title: string;
  releaseDate: string | null;
  genres: string;
  overview: string;
  posterPath: string | null;
}
