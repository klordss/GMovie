using GMovie.GraphQL.Data.Entities;

namespace GMovie.GraphQL.Data.Repositories;

/// <summary>
/// Repository interface for Person data access
/// </summary>
public interface IPersonRepository
{
    /// <summary>
    /// Get a single person by ID
    /// </summary>
    Task<Person?> GetPersonByIdAsync(int id);
    
    /// <summary>
    /// Get multiple people by their IDs (batch loading)
    /// </summary>
    Task<IEnumerable<Person>> GetPeopleByIdsAsync(IEnumerable<int> ids);
    
    /// <summary>
    /// Search people by name
    /// </summary>
    Task<IEnumerable<Person>> SearchPeopleAsync(string searchTerm);
    
    /// <summary>
    /// Get movies where this person was in the cast
    /// </summary>
    Task<IEnumerable<Movie>> GetMoviesByCastPersonAsync(int personId);
    
    /// <summary>
    /// Get movies where this person was in the crew
    /// </summary>
    Task<IEnumerable<Movie>> GetMoviesByCrewPersonAsync(int personId);
}

