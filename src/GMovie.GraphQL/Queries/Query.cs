using GMovie.GraphQL.Data.Entities;
using GMovie.GraphQL.Data.Repositories;
using HotChocolate;

namespace GMovie.GraphQL.Queries;

/// <summary>
/// Root GraphQL Query type
/// Defines all top-level queries available to clients
/// </summary>
public class Query
{
    #region Movie Queries

    /// <summary>
    /// Get all movies with pagination
    /// </summary>
    [GraphQLDescription("Get a paginated list of movies")]
    public async Task<IEnumerable<Movie>> GetMoviesAsync(
        [Service] IMovieRepository repository,
        int skip = 0,
        int take = 50)
    {
        return await repository.GetAllMoviesAsync(skip, take);
    }

    /// <summary>
    /// Get a single movie by ID
    /// </summary>
    [GraphQLDescription("Get a single movie by its ID")]
    public async Task<Movie?> GetMovieAsync(
        [Service] IMovieRepository repository,
        int id)
    {
        return await repository.GetMovieByIdAsync(id);
    }

    /// <summary>
    /// Search movies by title or overview
    /// </summary>
    [GraphQLDescription("Search movies by title, original title, or overview")]
    public async Task<IEnumerable<Movie>> SearchMoviesAsync(
        [Service] IMovieRepository repository,
        string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Enumerable.Empty<Movie>();
        }

        return await repository.SearchMoviesAsync(query);
    }

    /// <summary>
    /// Get total count of movies in the database
    /// </summary>
    [GraphQLDescription("Get the total number of movies in the database")]
    public async Task<int> GetMovieCountAsync(
        [Service] IMovieRepository repository)
    {
        return await repository.GetMovieCountAsync();
    }

    #endregion

    #region Genre Queries

    /// <summary>
    /// Get all genres
    /// </summary>
    [GraphQLDescription("Get all movie genres")]
    public async Task<IEnumerable<Genre>> GetGenresAsync(
        [Service] IGenreRepository repository)
    {
        return await repository.GetAllGenresAsync();
    }

    /// <summary>
    /// Get a single genre by ID
    /// </summary>
    [GraphQLDescription("Get a single genre by its ID")]
    public async Task<Genre?> GetGenreAsync(
        [Service] IGenreRepository repository,
        int id)
    {
        return await repository.GetGenreByIdAsync(id);
    }

    /// <summary>
    /// Get movies by genre with pagination
    /// </summary>
    [GraphQLDescription("Get movies filtered by a specific genre")]
    public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(
        [Service] IGenreRepository repository,
        int genreId,
        int skip = 0,
        int take = 50)
    {
        return await repository.GetMoviesByGenreAsync(genreId, skip, take);
    }

    #endregion

    #region Person Queries

    /// <summary>
    /// Get a single person by ID
    /// </summary>
    [GraphQLDescription("Get a single person (actor/crew member) by their ID")]
    public async Task<Person?> GetPersonAsync(
        [Service] IPersonRepository repository,
        int id)
    {
        return await repository.GetPersonByIdAsync(id);
    }

    /// <summary>
    /// Search people by name
    /// </summary>
    [GraphQLDescription("Search for people (actors/crew) by name")]
    public async Task<IEnumerable<Person>> SearchPeopleAsync(
        [Service] IPersonRepository repository,
        string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Enumerable.Empty<Person>();
        }

        return await repository.SearchPeopleAsync(query);
    }

    #endregion
}

