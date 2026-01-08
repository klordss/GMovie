import { gql } from '@apollo/client';

// Fragment for basic movie fields
export const MOVIE_BASIC_FIELDS = gql`
  fragment MovieBasicFields on Movie {
    id
    tmdbId
    title
    originalTitle
    overview
    tagline
    releaseDate
    runtime
    posterPath
    backdropPath
    voteAverage
    voteCount
    popularity
  }
`;

// Get paginated list of movies
export const GET_MOVIES = gql`
  ${MOVIE_BASIC_FIELDS}
  query GetMovies($skip: Int, $take: Int) {
    movies(skip: $skip, take: $take) {
      ...MovieBasicFields
    }
  }
`;

// Get single movie with details
export const GET_MOVIE = gql`
  ${MOVIE_BASIC_FIELDS}
  query GetMovie($id: Int!) {
    movie(id: $id) {
      ...MovieBasicFields
      budget
      revenue
      status
      homepage
      originalLanguage
      genres {
        id
        name
      }
      cast(take: 10) {
        id
        character
        castOrder
        person {
          id
          name
          profilePath
        }
      }
      crew(take: 5) {
        id
        job
        department
        person {
          id
          name
        }
      }
    }
  }
`;

// Search movies by title
export const SEARCH_MOVIES = gql`
  ${MOVIE_BASIC_FIELDS}
  query SearchMovies($query: String!) {
    searchMovies(query: $query) {
      ...MovieBasicFields
    }
  }
`;

// Get all genres
export const GET_GENRES = gql`
  query GetGenres {
    genres {
      id
      tmdbId
      name
    }
  }
`;

// Get movies by genre
export const GET_MOVIES_BY_GENRE = gql`
  ${MOVIE_BASIC_FIELDS}
  query GetMoviesByGenre($genreId: Int!, $skip: Int, $take: Int) {
    moviesByGenre(genreId: $genreId, skip: $skip, take: $take) {
      ...MovieBasicFields
    }
  }
`;

// Get movie count
export const GET_MOVIE_COUNT = gql`
  query GetMovieCount {
    movieCount
  }
`;

