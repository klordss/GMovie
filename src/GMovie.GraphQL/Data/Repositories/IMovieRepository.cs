using GMovie.GraphQL.Data.Entities;

namespace GMovie.GraphQL.Data.Repositories;

/// <summary>
/// Repository interface for Movie data access
/// </summary>
public interface IMovieRepository
{
    /// <summary>
    /// Get all movies with optional pagination
    /// </summary>
    Task<IEnumerable<Movie>> GetAllMoviesAsync(int skip = 0, int take = 50);
    
    /// <summary>
    /// Get a single movie by ID
    /// </summary>
    Task<Movie?> GetMovieByIdAsync(int id);
    
    /// <summary>
    /// Search movies by title
    /// </summary>
    Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm);
    
    /// <summary>
    /// Get total count of movies
    /// </summary>
    Task<int> GetMovieCountAsync();
    
    /// <summary>
    /// Get genres for a specific movie
    /// </summary>
    Task<IEnumerable<Genre>> GetMovieGenresAsync(int movieId);
    
    /// <summary>
    /// Get cast members for a specific movie
    /// </summary>
    Task<IEnumerable<CastMember>> GetMovieCastAsync(int movieId);
    
    /// <summary>
    /// Get crew members for a specific movie
    /// </summary>
    Task<IEnumerable<CrewMember>> GetMovieCrewAsync(int movieId);
}

