export interface Movie {
  id: number;
  tmdbId: number;
  title: string;
  originalTitle?: string;
  overview?: string;
  tagline?: string;
  releaseDate?: string;
  runtime?: number;
  budget?: number;
  revenue?: number;
  originalLanguage?: string;
  status?: string;
  homepage?: string;
  posterPath?: string;
  backdropPath?: string;
  popularity?: number;
  voteAverage?: number;
  voteCount?: number;
  adult: boolean;
  video: boolean;
  genres?: Genre[];
  cast?: CastMember[];
  crew?: CrewMember[];
}

export interface Genre {
  id: number;
  tmdbId: number;
  name: string;
}

export interface Person {
  id: number;
  tmdbId: number;
  name: string;
  gender?: number;
  profilePath?: string;
}

export interface CastMember {
  id: number;
  movieId: number;
  personId: number;
  character: string;
  castOrder: number;
  person?: Person;
}

export interface CrewMember {
  id: number;
  movieId: number;
  personId: number;
  job: string;
  department: string;
  person?: Person;
}


