'use client';

import { useState, useEffect } from 'react';
import { useQuery } from '@apollo/client';
import { useSearchParams } from 'next/navigation';
import { SEARCH_MOVIES } from '@/lib/queries';
import Header from '@/components/Header';
import MovieGrid from '@/components/MovieGrid';
import { LoadingSkeleton } from '@/components/Loading';
import ErrorMessage from '@/components/ErrorMessage';

export default function SearchPage() {
  const searchParams = useSearchParams();
  const queryParam = searchParams.get('q');
  const [searchQuery, setSearchQuery] = useState(queryParam || '');
  const [debouncedQuery, setDebouncedQuery] = useState(queryParam || '');

  // Debounce search query
  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedQuery(searchQuery);
    }, 500);

    return () => clearTimeout(timer);
  }, [searchQuery]);

  const { data, loading, error } = useQuery(SEARCH_MOVIES, {
    variables: { query: debouncedQuery },
    skip: !debouncedQuery || debouncedQuery.trim().length < 2,
  });

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
  };

  const shouldShowResults = debouncedQuery && debouncedQuery.trim().length >= 2;

  return (
    <div className="min-h-screen bg-gradient-to-b from-gray-900 via-black to-black">
      <Header />

      <main className="container mx-auto px-4 py-12">
        {/* Page Header */}
        <div className="mb-12">
          <h1 className="text-4xl md:text-5xl font-bold text-white mb-6">
            Search Movies
          </h1>

          {/* Search Bar */}
          <form onSubmit={handleSearch} className="max-w-2xl">
            <div className="relative">
              <input
                type="text"
                placeholder="Search for movies by title..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="input-field w-full pl-12 pr-4 py-4 text-lg"
                autoFocus
              />
              <svg
                className="absolute left-4 top-1/2 transform -translate-y-1/2 w-6 h-6 text-gray-400"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
                />
              </svg>
              {searchQuery && (
                <button
                  type="button"
                  onClick={() => setSearchQuery('')}
                  className="absolute right-4 top-1/2 transform -translate-y-1/2 text-gray-400 hover:text-white"
                >
                  <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
                  </svg>
                </button>
              )}
            </div>
          </form>
        </div>

        {/* Search Results */}
        {!shouldShowResults ? (
          <div className="text-center py-20">
            <div className="text-6xl mb-4">🔍</div>
            <h2 className="text-2xl font-bold text-white mb-2">
              Start Searching
            </h2>
            <p className="text-gray-400">
              Enter at least 2 characters to search for movies
            </p>
          </div>
        ) : loading ? (
          <LoadingSkeleton />
        ) : error ? (
          <ErrorMessage message={error.message} />
        ) : data?.searchMovies.length === 0 ? (
          <div className="text-center py-20">
            <div className="text-6xl mb-4">😔</div>
            <h2 className="text-2xl font-bold text-white mb-2">
              No Results Found
            </h2>
            <p className="text-gray-400">
              Try searching with different keywords
            </p>
          </div>
        ) : (
          <>
            <div className="mb-6">
              <h2 className="text-2xl font-bold text-white">
                Search Results for &quot;{debouncedQuery}&quot;
              </h2>
              <p className="text-gray-400 mt-2">
                Found {data.searchMovies.length} {data.searchMovies.length === 1 ? 'movie' : 'movies'}
              </p>
            </div>

            <MovieGrid movies={data.searchMovies} />
          </>
        )}
      </main>
    </div>
  );
}


