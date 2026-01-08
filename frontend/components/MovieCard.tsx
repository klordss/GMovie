import Link from 'next/link';
import { Movie } from '@/types/movie';

interface MovieCardProps {
  movie: Movie;
}

export default function MovieCard({ movie }: MovieCardProps) {
  // Create a placeholder with the movie title
  const placeholderUrl = `https://placehold.co/500x750/1f2937/ffffff/png?text=${encodeURIComponent(movie.title)}&font=roboto`;
  
  // Try TMDB image first, fallback to placeholder
  const posterUrl = movie.posterPath
    ? `https://image.tmdb.org/t/p/w500${movie.posterPath}`
    : placeholderUrl;

  const year = movie.releaseDate
    ? new Date(movie.releaseDate).getFullYear()
    : 'N/A';

  return (
    <Link href={`/movies/${movie.id}`}>
      <div className="group cursor-pointer animate-fade-in">
        <div className="relative aspect-[2/3] overflow-hidden rounded-lg bg-gray-800">
          {/* Poster Image */}
          <img
            src={posterUrl}
            alt={movie.title}
            className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-110"
            onError={(e) => {
              const target = e.target as HTMLImageElement;
              // Fallback to placeholder if TMDB image fails
              target.src = placeholderUrl;
            }}
          />
          
          {/* Overlay on Hover */}
          <div className="absolute inset-0 bg-gradient-to-t from-black via-black/50 to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-300">
            <div className="absolute bottom-0 left-0 right-0 p-4">
              <div className="flex items-center justify-between mb-2">
                <span className="flex items-center space-x-1 text-yellow-400 font-semibold">
                  <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 20 20">
                    <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                  </svg>
                  <span>{movie.voteAverage?.toFixed(1) || 'N/A'}</span>
                </span>
                <span className="text-gray-300 text-sm">{year}</span>
              </div>
              {movie.overview && (
                <p className="text-gray-300 text-sm line-clamp-3">
                  {movie.overview}
                </p>
              )}
            </div>
          </div>

          {/* Rating Badge (Always Visible) */}
          <div className="absolute top-2 right-2 bg-black/80 backdrop-blur-sm px-2 py-1 rounded-md">
            <span className="text-yellow-400 font-bold text-sm">
              ⭐ {movie.voteAverage?.toFixed(1) || 'N/A'}
            </span>
          </div>
        </div>

        {/* Movie Info */}
        <div className="mt-3">
          <h3 className="text-white font-semibold line-clamp-1 group-hover:text-primary-400 transition-colors">
            {movie.title}
          </h3>
          <p className="text-gray-400 text-sm mt-1">{year}</p>
        </div>
      </div>
    </Link>
  );
}

