using Dapper;
using GMovie.GraphQL.Data.Entities;
using Microsoft.Data.SqlClient;

namespace GMovie.GraphQL.Data.Repositories;

/// <summary>
/// Repository implementation for Person data access using Dapper
/// </summary>
public class PersonRepository : IPersonRepository
{
    private readonly string _connectionString;

    public PersonRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<Person?> GetPersonByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT Id, TmdbId, Name, Gender, ProfilePath
            FROM People
            WHERE Id = @Id";
        
        return await connection.QuerySingleOrDefaultAsync<Person>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Person>> GetPeopleByIdsAsync(IEnumerable<int> ids)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT Id, TmdbId, Name, Gender, ProfilePath
            FROM People
            WHERE Id IN @Ids";
        
        return await connection.QueryAsync<Person>(sql, new { Ids = ids });
    }

    public async Task<IEnumerable<Person>> SearchPeopleAsync(string searchTerm)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT Id, TmdbId, Name, Gender, ProfilePath
            FROM People
            WHERE Name LIKE @SearchTerm
            ORDER BY Name";
        
        return await connection.QueryAsync<Person>(sql, new { SearchTerm = $"%{searchTerm}%" });
    }

    public async Task<IEnumerable<Movie>> GetMoviesByCastPersonAsync(int personId)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                m.Id, m.TmdbId, m.Title, m.OriginalTitle, m.Overview, m.Tagline,
                m.ReleaseDate, m.Runtime, m.Budget, m.Revenue, m.OriginalLanguage,
                m.Status, m.Homepage, m.PosterPath, m.BackdropPath,
                m.Popularity, m.VoteAverage, m.VoteCount, m.Adult, m.Video, m.CreatedAt
            FROM Movies m
            INNER JOIN MovieCast mc ON m.Id = mc.MovieId
            WHERE mc.PersonId = @PersonId
            ORDER BY m.ReleaseDate DESC";
        
        return await connection.QueryAsync<Movie>(sql, new { PersonId = personId });
    }

    public async Task<IEnumerable<Movie>> GetMoviesByCrewPersonAsync(int personId)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                m.Id, m.TmdbId, m.Title, m.OriginalTitle, m.Overview, m.Tagline,
                m.ReleaseDate, m.Runtime, m.Budget, m.Revenue, m.OriginalLanguage,
                m.Status, m.Homepage, m.PosterPath, m.BackdropPath,
                m.Popularity, m.VoteAverage, m.VoteCount, m.Adult, m.Video, m.CreatedAt
            FROM Movies m
            INNER JOIN MovieCrew mc ON m.Id = mc.MovieId
            WHERE mc.PersonId = @PersonId
            ORDER BY m.ReleaseDate DESC";
        
        return await connection.QueryAsync<Movie>(sql, new { PersonId = personId });
    }
}

