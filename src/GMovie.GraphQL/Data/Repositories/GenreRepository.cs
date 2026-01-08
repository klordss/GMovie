using Dapper;
using GMovie.GraphQL.Data.Entities;
using Microsoft.Data.SqlClient;

namespace GMovie.GraphQL.Data.Repositories;

/// <summary>
/// Repository implementation for Genre data access using Dapper
/// </summary>
public class GenreRepository : IGenreRepository
{
    private readonly string _connectionString;

    public GenreRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Genre>> GetAllGenresAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT Id, TmdbId, Name
            FROM Genres
            ORDER BY Name";
        
        return await connection.QueryAsync<Genre>(sql);
    }

    public async Task<Genre?> GetGenreByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT Id, TmdbId, Name
            FROM Genres
            WHERE Id = @Id";
        
        return await connection.QuerySingleOrDefaultAsync<Genre>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId, int skip = 0, int take = 50)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                m.Id, m.TmdbId, m.Title, m.OriginalTitle, m.Overview, m.Tagline,
                m.ReleaseDate, m.Runtime, m.Budget, m.Revenue, m.OriginalLanguage,
                m.Status, m.Homepage, m.PosterPath, m.BackdropPath,
                m.Popularity, m.VoteAverage, m.VoteCount, m.Adult, m.Video, m.CreatedAt
            FROM Movies m
            INNER JOIN MovieGenres mg ON m.Id = mg.MovieId
            WHERE mg.GenreId = @GenreId
            ORDER BY m.Popularity DESC
            OFFSET @Skip ROWS
            FETCH NEXT @Take ROWS ONLY";
        
        return await connection.QueryAsync<Movie>(sql, new { GenreId = genreId, Skip = skip, Take = take });
    }
}

