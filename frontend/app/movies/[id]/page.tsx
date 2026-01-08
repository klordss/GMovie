'use client';

import { useQuery } from '@apollo/client';
import { GET_MOVIE } from '@/lib/queries';
import { Movie } from '@/types/movie';
import Header from '@/components/Header';
import Loading from '@/components/Loading';
import ErrorMessage from '@/components/ErrorMessage';
import Link from 'next/link';
import { use } from 'react';

export default function MovieDetailPage({ params }: { params: Promise<{ id: string }> }) {
  const resolvedParams = use(params);
  const movieId = parseInt(resolvedParams.id);

  const { data, loading, error, refetch } = useQuery(GET_MOVIE, {
    variables: { id: movieId },
  });

  if (loading) {
    return (
      <div className="min-h-screen bg-black">
        <Header />
        <Loading />
      </div>
    );
  }

  if (error) {
    return (
      <div className="min-h-screen bg-black">
        <Header />
        <div className="container mx-auto px-4 py-12">
          <ErrorMessage message={error.message} retry={() => refetch()} />
        </div>
      </div>
    );
  }

  const movie: Movie = data?.movie;

  if (!movie) {
    return (
      <div className="min-h-screen bg-black">
        <Header />
        <div className="container mx-auto px-4 py-12">
          <ErrorMessage message="Movie not found" />
        </div>
      </div>
    );
  }

  // Create placeholders with movie title
  const posterPlaceholder = `https://placehold.co/500x750/1f2937/ffffff/png?text=${encodeURIComponent(movie.title)}&font=roboto`;
  const backdropPlaceholder = `https://placehold.co/1920x1080/1f2937/ffffff/png?text=${encodeURIComponent(movie.title)}&font=roboto`;

  const backdropUrl = movie.backdropPath
    ? `https://image.tmdb.org/t/p/original${movie.backdropPath}`
    : backdropPlaceholder;

  const posterUrl = movie.posterPath
    ? `https://image.tmdb.org/t/p/w500${movie.posterPath}`
    : posterPlaceholder;

  const year = movie.releaseDate ? new Date(movie.releaseDate).getFullYear() : 'N/A';
  const releaseDate = movie.releaseDate
    ? new Date(movie.releaseDate).toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
      })
    : 'N/A';

  const formatMoney = (amount?: number) => {
    if (!amount) return 'N/A';
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD',
      maximumFractionDigits: 0,
    }).format(amount);
  };

  const formatRuntime = (minutes?: number) => {
    if (!minutes) return 'N/A';
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return `${hours}h ${mins}m`;
  };

  return (
    <div className="min-h-screen bg-black">
      <Header />

      {/* Backdrop Hero Section */}
      <div className="relative h-[70vh] overflow-hidden">
        <img
          src={backdropUrl}
          alt={movie.title}
          className="absolute inset-0 w-full h-full object-cover"
          onError={(e) => {
            const target = e.target as HTMLImageElement;
            target.src = backdropPlaceholder;
          }}
        />
        <div className="absolute inset-0 bg-gradient-to-t from-black via-black/70 to-transparent"></div>
        <div className="absolute inset-0 bg-gradient-to-r from-black via-transparent to-transparent"></div>

        {/* Movie Info Overlay */}
        <div className="absolute bottom-0 left-0 right-0 pb-12">
          <div className="container mx-auto px-4">
            <div className="flex flex-col md:flex-row gap-8">
              {/* Poster */}
              <div className="flex-shrink-0">
                <img
                  src={posterUrl}
                  alt={movie.title}
                  className="w-48 md:w-64 rounded-lg shadow-2xl"
                  onError={(e) => {
                    const target = e.target as HTMLImageElement;
                    target.src = posterPlaceholder;
                  }}
                />
              </div>

              {/* Info */}
              <div className="flex-1 flex flex-col justify-end space-y-4">
                <h1 className="text-4xl md:text-6xl font-bold text-white">
                  {movie.title}
                </h1>
                
                {movie.tagline && (
                  <p className="text-xl text-gray-300 italic">&quot;{movie.tagline}&quot;</p>
                )}

                <div className="flex flex-wrap items-center gap-4 text-gray-300">
                  <span className="flex items-center space-x-1 text-yellow-400 text-xl font-bold">
                    <svg className="w-6 h-6" fill="currentColor" viewBox="0 0 20 20">
                      <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                    </svg>
                    <span>{movie.voteAverage?.toFixed(1) || 'N/A'}</span>
                  </span>
                  <span>•</span>
                  <span>{year}</span>
                  <span>•</span>
                  <span>{formatRuntime(movie.runtime)}</span>
                  <span>•</span>
                  <span className="uppercase text-sm">{movie.originalLanguage}</span>
                </div>

                {/* Genres */}
                {movie.genres && movie.genres.length > 0 && (
                  <div className="flex flex-wrap gap-2">
                    {movie.genres.map((genre) => (
                      <Link
                        key={genre.id}
                        href={`/genres?id=${genre.id}`}
                        className="px-4 py-1 bg-primary-600/80 hover:bg-primary-600 text-white rounded-full text-sm transition-colors"
                      >
                        {genre.name}
                      </Link>
                    ))}
                  </div>
                )}
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Main Content */}
      <div className="container mx-auto px-4 py-12">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-12">
          {/* Main Column */}
          <div className="lg:col-span-2 space-y-8">
            {/* Overview */}
            <section>
              <h2 className="text-2xl font-bold text-white mb-4">Overview</h2>
              <p className="text-gray-300 text-lg leading-relaxed">
                {movie.overview || 'No overview available.'}
              </p>
            </section>

            {/* Cast */}
            {movie.cast && movie.cast.length > 0 && (
              <section>
                <h2 className="text-2xl font-bold text-white mb-6">Cast</h2>
                <div className="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 gap-4">
                  {movie.cast.map((member) => {
                    const profilePlaceholder = `https://placehold.co/185x278/374151/ffffff/png?text=${encodeURIComponent(member.person?.name || 'Actor')}&font=roboto`;
                    const profileUrl = member.person?.profilePath 
                      ? `https://image.tmdb.org/t/p/w185${member.person.profilePath}`
                      : profilePlaceholder;
                    
                    return (
                      <div key={member.id} className="text-center">
                        <div className="aspect-square bg-gray-800 rounded-lg mb-2 overflow-hidden">
                          <img
                            src={profileUrl}
                            alt={member.person?.name}
                            className="w-full h-full object-cover"
                            onError={(e) => {
                              const target = e.target as HTMLImageElement;
                              target.src = profilePlaceholder;
                            }}
                          />
                        </div>
                        <p className="text-white font-semibold text-sm line-clamp-1">
                          {member.person?.name}
                        </p>
                        <p className="text-gray-400 text-xs line-clamp-1">
                          {member.character}
                        </p>
                      </div>
                    );
                  })}
                </div>
              </section>
            )}

            {/* Crew */}
            {movie.crew && movie.crew.length > 0 && (
              <section>
                <h2 className="text-2xl font-bold text-white mb-6">Crew</h2>
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                  {movie.crew.map((member) => (
                    <div key={member.id} className="flex items-center space-x-3 bg-gray-800/50 p-3 rounded-lg">
                      <div className="w-12 h-12 bg-gray-700 rounded-full flex items-center justify-center text-xl flex-shrink-0">
                        👤
                      </div>
                      <div className="flex-1 min-w-0">
                        <p className="text-white font-semibold truncate">
                          {member.person?.name}
                        </p>
                        <p className="text-gray-400 text-sm truncate">
                          {member.job}
                        </p>
                      </div>
                    </div>
                  ))}
                </div>
              </section>
            )}
          </div>

          {/* Sidebar */}
          <div className="space-y-6">
            {/* Movie Facts */}
            <div className="bg-gray-800/50 rounded-lg p-6 space-y-4">
              <h3 className="text-xl font-bold text-white mb-4">Movie Facts</h3>
              
              <div>
                <p className="text-gray-400 text-sm">Status</p>
                <p className="text-white font-semibold">{movie.status || 'N/A'}</p>
              </div>

              <div>
                <p className="text-gray-400 text-sm">Release Date</p>
                <p className="text-white font-semibold">{releaseDate}</p>
              </div>

              <div>
                <p className="text-gray-400 text-sm">Runtime</p>
                <p className="text-white font-semibold">{formatRuntime(movie.runtime)}</p>
              </div>

              <div>
                <p className="text-gray-400 text-sm">Budget</p>
                <p className="text-white font-semibold">{formatMoney(movie.budget)}</p>
              </div>

              <div>
                <p className="text-gray-400 text-sm">Revenue</p>
                <p className="text-white font-semibold">{formatMoney(movie.revenue)}</p>
              </div>

              <div>
                <p className="text-gray-400 text-sm">Votes</p>
                <p className="text-white font-semibold">
                  {movie.voteCount?.toLocaleString() || 'N/A'}
                </p>
              </div>

              {movie.homepage && (
                <div>
                  <a
                    href={movie.homepage}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="block w-full text-center btn-primary"
                  >
                    Visit Homepage
                  </a>
                </div>
              )}
            </div>
          </div>
        </div>

        {/* Back Button */}
        <div className="mt-12">
          <Link href="/" className="btn-secondary inline-flex items-center space-x-2">
            <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M10 19l-7-7m0 0l7-7m-7 7h18" />
            </svg>
            <span>Back to Home</span>
          </Link>
        </div>
      </div>
    </div>
  );
}

