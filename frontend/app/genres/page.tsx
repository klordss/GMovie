'use client';

import { useState, useEffect } from 'react';
import { useQuery } from '@apollo/client';
import { useSearchParams } from 'next/navigation';
import { GET_GENRES, GET_MOVIES_BY_GENRE } from '@/lib/queries';
import { Genre } from '@/types/movie';
import Header from '@/components/Header';
import MovieGrid from '@/components/MovieGrid';
import { LoadingSkeleton } from '@/components/Loading';
import ErrorMessage from '@/components/ErrorMessage';

export default function GenresPage() {
  const searchParams = useSearchParams();
  const genreIdParam = searchParams.get('id');
  
  const [selectedGenre, setSelectedGenre] = useState<number | null>(
    genreIdParam ? parseInt(genreIdParam) : null
  );
  const [page, setPage] = useState(1);
  const itemsPerPage = 24;
  const skip = (page - 1) * itemsPerPage;

  const { data: genresData, loading: genresLoading } = useQuery(GET_GENRES);

  const { data: moviesData, loading: moviesLoading, error } = useQuery(
    GET_MOVIES_BY_GENRE,
    {
      variables: {
        genreId: selectedGenre,
        skip,
        take: itemsPerPage,
      },
      skip: !selectedGenre,
    }
  );

  useEffect(() => {
    if (genreIdParam) {
      setSelectedGenre(parseInt(genreIdParam));
    }
  }, [genreIdParam]);

  const handleGenreSelect = (genreId: number) => {
    setSelectedGenre(genreId);
    setPage(1);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handlePrevious = () => {
    if (page > 1) {
      setPage(page - 1);
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  };

  const handleNext = () => {
    if (moviesData?.moviesByGenre.length === itemsPerPage) {
      setPage(page + 1);
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  };

  const selectedGenreName = genresData?.genres.find(
    (g: Genre) => g.id === selectedGenre
  )?.name;

  return (
    <div className="min-h-screen bg-gradient-to-b from-gray-900 via-black to-black">
      <Header />

      <main className="container mx-auto px-4 py-12">
        {/* Page Header */}
        <div className="mb-12">
          <h1 className="text-4xl md:text-5xl font-bold text-white mb-4">
            Browse by Genre
          </h1>
          <p className="text-gray-400 text-lg">
            Explore movies by your favorite genres
          </p>
        </div>

        {/* Genre Pills */}
        {genresLoading ? (
          <div className="flex gap-2 mb-12 overflow-x-auto pb-4">
            {[...Array(10)].map((_, i) => (
              <div key={i} className="h-10 w-24 bg-gray-800 rounded-full animate-pulse"></div>
            ))}
          </div>
        ) : (
          <div className="flex flex-wrap gap-3 mb-12">
            {genresData?.genres.map((genre: Genre) => (
              <button
                key={genre.id}
                onClick={() => handleGenreSelect(genre.id)}
                className={`px-6 py-3 rounded-full font-semibold transition-all ${
                  selectedGenre === genre.id
                    ? 'bg-primary-600 text-white scale-105'
                    : 'bg-gray-800 text-gray-300 hover:bg-gray-700'
                }`}
              >
                {genre.name}
              </button>
            ))}
          </div>
        )}

        {/* Movies Section */}
        {!selectedGenre ? (
          <div className="text-center py-20">
            <div className="text-6xl mb-4">🎭</div>
            <h2 className="text-2xl font-bold text-white mb-2">
              Select a Genre
            </h2>
            <p className="text-gray-400">
              Choose a genre above to see movies
            </p>
          </div>
        ) : moviesLoading ? (
          <LoadingSkeleton />
        ) : error ? (
          <ErrorMessage message={error.message} />
        ) : moviesData?.moviesByGenre.length === 0 ? (
          <div className="text-center py-20">
            <div className="text-6xl mb-4">🎬</div>
            <h2 className="text-2xl font-bold text-white mb-2">
              No Movies Found
            </h2>
            <p className="text-gray-400">
              No movies available in this genre
            </p>
          </div>
        ) : (
          <>
            <div className="mb-6">
              <h2 className="text-2xl font-bold text-white">
                {selectedGenreName} Movies
              </h2>
            </div>

            <MovieGrid movies={moviesData.moviesByGenre} />

            {/* Pagination */}
            {moviesData.moviesByGenre.length > 0 && (
              <>
                <div className="mt-12 flex items-center justify-center gap-4">
                  <button
                    onClick={handlePrevious}
                    disabled={page === 1}
                    className="btn-secondary disabled:opacity-50 disabled:cursor-not-allowed flex items-center space-x-2"
                  >
                    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
                    </svg>
                    <span>Previous</span>
                  </button>

                  <span className="text-white font-semibold px-6 py-3">
                    Page {page}
                  </span>

                  <button
                    onClick={handleNext}
                    disabled={moviesData.moviesByGenre.length < itemsPerPage}
                    className="btn-secondary disabled:opacity-50 disabled:cursor-not-allowed flex items-center space-x-2"
                  >
                    <span>Next</span>
                    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5l7 7-7 7" />
                    </svg>
                  </button>
                </div>

                <div className="mt-6 text-center text-gray-400">
                  Showing {skip + 1} - {skip + moviesData.moviesByGenre.length} movies
                </div>
              </>
            )}
          </>
        )}
      </main>
    </div>
  );
}


