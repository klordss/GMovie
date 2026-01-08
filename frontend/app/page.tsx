'use client';

import { useQuery } from '@apollo/client';
import { GET_MOVIES, GET_GENRES } from '@/lib/queries';
import { Movie, Genre } from '@/types/movie';
import Header from '@/components/Header';
import MovieGrid from '@/components/MovieGrid';
import { LoadingSkeleton } from '@/components/Loading';
import ErrorMessage from '@/components/ErrorMessage';
import Link from 'next/link';

export default function Home() {
  const { data: moviesData, loading: moviesLoading, error: moviesError, refetch } = useQuery(GET_MOVIES, {
    variables: { skip: 0, take: 18 },
  });

  const { data: genresData } = useQuery(GET_GENRES);

  return (
    <div className="min-h-screen bg-gradient-to-b from-gray-900 via-black to-black">
      <Header />

      <main>
        {/* Hero Section */}
        <section className="relative h-[60vh] flex items-center justify-center overflow-hidden">
          <div className="absolute inset-0 bg-gradient-to-b from-transparent via-black/50 to-black z-10"></div>
          <div className="absolute inset-0 bg-gradient-to-r from-primary-900/20 to-purple-900/20"></div>
          
          <div className="relative z-20 text-center px-4 max-w-4xl mx-auto animate-slide-up">
            <h1 className="text-5xl md:text-7xl font-bold text-white mb-6">
              Discover Amazing <span className="text-primary-500">Movies</span>
            </h1>
            <p className="text-xl md:text-2xl text-gray-300 mb-8">
              Browse thousands of movies from the TMDB 5000 dataset
            </p>
            <div className="flex flex-wrap justify-center gap-4">
              <Link href="/movies" className="btn-primary">
                Explore Movies
              </Link>
              <Link href="/genres" className="btn-secondary">
                Browse Genres
              </Link>
            </div>
          </div>
        </section>

        {/* Genres Section */}
        {genresData && (
          <section className="container mx-auto px-4 py-8">
            <div className="flex items-center space-x-4 overflow-x-auto pb-4 scrollbar-hide">
              <span className="text-gray-400 font-medium whitespace-nowrap">Genres:</span>
              {genresData.genres.map((genre: Genre) => (
                <Link
                  key={genre.id}
                  href={`/genres?id=${genre.id}`}
                  className="px-4 py-2 bg-gray-800 hover:bg-gray-700 text-white rounded-full text-sm whitespace-nowrap transition-colors"
                >
                  {genre.name}
                </Link>
              ))}
            </div>
          </section>
        )}

        {/* Movies Section */}
        <section className="container mx-auto px-4 py-12">
          {moviesLoading && <LoadingSkeleton />}
          
          {moviesError && (
            <ErrorMessage 
              message={moviesError.message}
              retry={() => refetch()}
            />
          )}
          
          {moviesData && (
            <MovieGrid 
              movies={moviesData.movies} 
              title="Popular Movies"
            />
          )}
        </section>

        {/* Stats Section */}
        <section className="container mx-auto px-4 py-12">
          <div className="bg-gradient-to-r from-primary-900/20 to-purple-900/20 rounded-2xl p-8 text-center">
            <h3 className="text-3xl font-bold text-white mb-4">
              Powered by GraphQL
            </h3>
            <p className="text-gray-300 text-lg mb-6">
              Real-time movie data with blazing-fast queries
            </p>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-6 max-w-3xl mx-auto">
              <div className="bg-black/30 rounded-lg p-4">
                <div className="text-3xl font-bold text-primary-400 mb-2">
                  {moviesData?.movies.length || 0}+
                </div>
                <div className="text-gray-400">Movies Loaded</div>
              </div>
              <div className="bg-black/30 rounded-lg p-4">
                <div className="text-3xl font-bold text-primary-400 mb-2">
                  {genresData?.genres.length || 0}
                </div>
                <div className="text-gray-400">Genres</div>
              </div>
              <div className="bg-black/30 rounded-lg p-4">
                <div className="text-3xl font-bold text-primary-400 mb-2">
                  Fast
                </div>
                <div className="text-gray-400">GraphQL API</div>
              </div>
            </div>
          </div>
        </section>
      </main>

      {/* Footer */}
      <footer className="border-t border-gray-800 mt-20">
        <div className="container mx-auto px-4 py-8">
          <div className="text-center text-gray-400">
            <p>🎬 GMovie - Movie Discovery Platform</p>
            <p className="text-sm mt-2">Powered by Next.js, GraphQL & HotChocolate</p>
          </div>
        </div>
      </footer>
    </div>
  );
}
