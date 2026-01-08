using Dapper;
using GMovie.GraphQL.Data.Entities;
using Microsoft.Data.SqlClient;

namespace GMovie.GraphQL.Data.Repositories;

/// <summary>
/// Repository implementation for Movie data access using Dapper
/// </summary>
public class MovieRepository : IMovieRepository
{
    private readonly string _connectionString;

    public MovieRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Movie>> GetAllMoviesAsync(int skip = 0, int take = 50)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                Id, TmdbId, Title, OriginalTitle, Overview, Tagline,
                ReleaseDate, Runtime, Budget, Revenue, OriginalLanguage,
                Status, Homepage, PosterPath, BackdropPath,
                Popularity, VoteAverage, VoteCount, Adult, Video, CreatedAt
            FROM Movies
            ORDER BY ReleaseDate DESC
            OFFSET @Skip ROWS
            FETCH NEXT @Take ROWS ONLY";
        
        return await connection.QueryAsync<Movie>(sql, new { Skip = skip, Take = take });
    }

    public async Task<Movie?> GetMovieByIdAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                Id, TmdbId, Title, OriginalTitle, Overview, Tagline,
                ReleaseDate, Runtime, Budget, Revenue, OriginalLanguage,
                Status, Homepage, PosterPath, BackdropPath,
                Popularity, VoteAverage, VoteCount, Adult, Video, CreatedAt
            FROM Movies
            WHERE Id = @Id";
        
        return await connection.QuerySingleOrDefaultAsync<Movie>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                Id, TmdbId, Title, OriginalTitle, Overview, Tagline,
                ReleaseDate, Runtime, Budget, Revenue, OriginalLanguage,
                Status, Homepage, PosterPath, BackdropPath,
                Popularity, VoteAverage, VoteCount, Adult, Video, CreatedAt
            FROM Movies
            WHERE Title LIKE @SearchTerm 
               OR OriginalTitle LIKE @SearchTerm
               OR Overview LIKE @SearchTerm
            ORDER BY Popularity DESC";
        
        return await connection.QueryAsync<Movie>(sql, new { SearchTerm = $"%{searchTerm}%" });
    }

    public async Task<int> GetMovieCountAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = "SELECT COUNT(*) FROM Movies";
        
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<IEnumerable<Genre>> GetMovieGenresAsync(int movieId)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT g.Id, g.TmdbId, g.Name
            FROM Genres g
            INNER JOIN MovieGenres mg ON g.Id = mg.GenreId
            WHERE mg.MovieId = @MovieId";
        
        return await connection.QueryAsync<Genre>(sql, new { MovieId = movieId });
    }

    public async Task<IEnumerable<CastMember>> GetMovieCastAsync(int movieId)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                mc.Id, mc.MovieId, mc.PersonId, mc.Character, mc.CastOrder,
                p.Id, p.TmdbId, p.Name, p.Gender, p.ProfilePath
            FROM MovieCast mc
            INNER JOIN People p ON mc.PersonId = p.Id
            WHERE mc.MovieId = @MovieId
            ORDER BY mc.CastOrder";
        
        var castDictionary = new Dictionary<int, CastMember>();
        
        await connection.QueryAsync<CastMember, Person, CastMember>(
            sql,
            (cast, person) =>
            {
                if (!castDictionary.TryGetValue(cast.Id, out var castEntry))
                {
                    castEntry = cast;
                    castEntry.Person = person;
                    castDictionary.Add(cast.Id, castEntry);
                }
                return castEntry;
            },
            new { MovieId = movieId },
            splitOn: "Id"
        );
        
        return castDictionary.Values;
    }

    public async Task<IEnumerable<CrewMember>> GetMovieCrewAsync(int movieId)
    {
        using var connection = new SqlConnection(_connectionString);
        
        var sql = @"
            SELECT 
                mc.Id, mc.MovieId, mc.PersonId, mc.Job, mc.Department,
                p.Id, p.TmdbId, p.Name, p.Gender, p.ProfilePath
            FROM MovieCrew mc
            INNER JOIN People p ON mc.PersonId = p.Id
            WHERE mc.MovieId = @MovieId
            ORDER BY 
                CASE mc.Job
                    WHEN 'Director' THEN 1
                    WHEN 'Producer' THEN 2
                    WHEN 'Writer' THEN 3
                    ELSE 4
                END";
        
        var crewDictionary = new Dictionary<int, CrewMember>();
        
        await connection.QueryAsync<CrewMember, Person, CrewMember>(
            sql,
            (crew, person) =>
            {
                if (!crewDictionary.TryGetValue(crew.Id, out var crewEntry))
                {
                    crewEntry = crew;
                    crewEntry.Person = person;
                    crewDictionary.Add(crew.Id, crewEntry);
                }
                return crewEntry;
            },
            new { MovieId = movieId },
            splitOn: "Id"
        );
        
        return crewDictionary.Values;
    }
}

