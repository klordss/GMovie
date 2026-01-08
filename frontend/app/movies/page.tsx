'use client';

import { useState } from 'react';
import { useQuery } from '@apollo/client';
import { GET_MOVIES } from '@/lib/queries';
import { Movie } from '@/types/movie';
import Header from '@/components/Header';
import MovieGrid from '@/components/MovieGrid';
import { LoadingSkeleton } from '@/components/Loading';
import ErrorMessage from '@/components/ErrorMessage';

export default function MoviesPage() {
  const [page, setPage] = useState(1);
  const itemsPerPage = 24;
  const skip = (page - 1) * itemsPerPage;

  const { data, loading, error, refetch } = useQuery(GET_MOVIES, {
    variables: { skip, take: itemsPerPage },
  });

  const handlePrevious = () => {
    if (page > 1) {
      setPage(page - 1);
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  };

  const handleNext = () => {
    if (data?.movies.length === itemsPerPage) {
      setPage(page + 1);
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-b from-gray-900 via-black to-black">
      <Header />

      <main className="container mx-auto px-4 py-12">
        {/* Page Header */}
        <div className="mb-12">
          <h1 className="text-4xl md:text-5xl font-bold text-white mb-4">
            Browse Movies
          </h1>
          <p className="text-gray-400 text-lg">
            Discover thousands of movies from our collection
          </p>
        </div>

        {/* Movies Grid */}
        {loading && <LoadingSkeleton />}

        {error && <ErrorMessage message={error.message} retry={() => refetch()} />}

        {data && (
          <>
            <MovieGrid movies={data.movies} />

            {/* Pagination */}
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
                disabled={!data.movies || data.movies.length < itemsPerPage}
                className="btn-secondary disabled:opacity-50 disabled:cursor-not-allowed flex items-center space-x-2"
              >
                <span>Next</span>
                <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5l7 7-7 7" />
                </svg>
              </button>
            </div>

            {/* Results Info */}
            <div className="mt-6 text-center text-gray-400">
              Showing {skip + 1} - {skip + (data.movies?.length || 0)} movies
            </div>
          </>
        )}
      </main>
    </div>
  );
}


