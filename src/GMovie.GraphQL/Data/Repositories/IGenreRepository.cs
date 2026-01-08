using GMovie.GraphQL.Data.Entities;

namespace GMovie.GraphQL.Data.Repositories;

/// <summary>
/// Repository interface for Genre data access
/// </summary>
public interface IGenreRepository
{
    /// <summary>
    /// Get all genres
    /// </summary>
    Task<IEnumerable<Genre>> GetAllGenresAsync();
    
    /// <summary>
    /// Get a single genre by ID
    /// </summary>
    Task<Genre?> GetGenreByIdAsync(int id);
    
    /// <summary>
    /// Get movies for a specific genre
    /// </summary>
    Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId, int skip = 0, int take = 50);
}

