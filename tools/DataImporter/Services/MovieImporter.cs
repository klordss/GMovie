using CsvHelper;
using CsvHelper.Configuration;
using DataImporter.Models;
using Microsoft.Data.SqlClient;
using System.Globalization;
using System.Text.Json;
using ShellProgressBar;

namespace DataImporter.Services;

/// <summary>
/// Service responsible for importing movie data from CSV files into SQL Server
/// Handles parsing JSON columns and managing database relationships
/// </summary>
public class MovieImporter
{
    private readonly ImportConfig _config;
    private readonly string _connectionString;

    // Cache for lookups to avoid duplicate inserts
    private Dictionary<int, int> _genreMapping = new();  // TMDB ID -> DB ID
    private Dictionary<int, int> _peopleMapping = new(); // TMDB ID -> DB ID
    private Dictionary<int, int> _movieMapping = new();  // TMDB ID -> DB ID
    private Dictionary<int, int> _keywordMapping = new();
    private Dictionary<int, int> _companyMapping = new();

    public MovieImporter(ImportConfig config)
    {
        _config = config;
        _connectionString = config.ConnectionString;
    }

    /// <summary>
    /// Imports movies from the CSV file
    /// This includes: Movies, Genres, Keywords, Production Companies and their relationships
    /// </summary>
    public async Task<int> ImportMoviesAsync()
    {
        Console.WriteLine("📖 Reading movies CSV file...");
        
        var movies = ReadMoviesCsv();
        Console.WriteLine($"   Found {movies.Count} movies in CSV");
        Console.WriteLine();

        var options = new ProgressBarOptions
        {
            ForegroundColor = ConsoleColor.Cyan,
            BackgroundColor = ConsoleColor.DarkGray,
            ProgressCharacter = '─',
            ProgressBarOnBottom = true
        };

        using var progressBar = new ProgressBar(movies.Count, "Importing movies...", options);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        int importedCount = 0;

        foreach (var movie in movies)
        {
            try
            {
                // 1. Insert/Get Genres
                var genreIds = await ProcessGenresAsync(movie, connection);

                // 2. Insert/Get Keywords
                var keywordIds = await ProcessKeywordsAsync(movie, connection);

                // 3. Insert/Get Production Companies
                var companyIds = await ProcessProductionCompaniesAsync(movie, connection);

                // 4. Insert Movie
                var movieId = await InsertMovieAsync(movie, connection);
                _movieMapping[movie.Id] = movieId;

                // 5. Link Movie to Genres
                await LinkMovieGenresAsync(movieId, genreIds, connection);

                // 6. Link Movie to Keywords
                await LinkMovieKeywordsAsync(movieId, keywordIds, connection);

                // 7. Link Movie to Production Companies
                await LinkMovieProductionCompaniesAsync(movieId, companyIds, connection);

                importedCount++;
                progressBar.Tick($"Imported: {movie.Title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Error importing movie '{movie.Title}': {ex.Message}");
            }
        }

        return importedCount;
    }

    /// <summary>
    /// Imports cast and crew from the credits CSV file
    /// </summary>
    public async Task<(int castCount, int crewCount)> ImportCreditsAsync()
    {
        Console.WriteLine("📖 Reading credits CSV file...");
        
        var credits = ReadCreditsCsv();
        Console.WriteLine($"   Found credits for {credits.Count} movies");
        Console.WriteLine();

        var options = new ProgressBarOptions
        {
            ForegroundColor = ConsoleColor.Green,
            BackgroundColor = ConsoleColor.DarkGray,
            ProgressCharacter = '─',
            ProgressBarOnBottom = true
        };

        using var progressBar = new ProgressBar(credits.Count, "Importing cast & crew...", options);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        int totalCast = 0;
        int totalCrew = 0;

        foreach (var credit in credits)
        {
            try
            {
                // Check if movie exists in our database
                if (!_movieMapping.ContainsKey(credit.MovieId))
                {
                    progressBar.Tick();
                    continue;
                }

                var movieId = _movieMapping[credit.MovieId];

                // Process cast
                var castCount = await ProcessCastAsync(movieId, credit, connection);
                totalCast += castCount;

                // Process crew
                var crewCount = await ProcessCrewAsync(movieId, credit, connection);
                totalCrew += crewCount;

                progressBar.Tick($"Processed: {credit.Title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Error importing credits for '{credit.Title}': {ex.Message}");
            }
        }

        return (totalCast, totalCrew);
    }

    /// <summary>
    /// Prints database statistics after import
    /// </summary>
    public async Task PrintStatisticsAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        var stats = new Dictionary<string, int>();

        var tables = new[] { "Movies", "Genres", "People", "Keywords", "ProductionCompanies", 
                             "MovieGenres", "MovieCast", "MovieCrew" };

        foreach (var table in tables)
        {
            var cmd = new SqlCommand($"SELECT COUNT(*) FROM {table}", connection);
            stats[table] = (int)await cmd.ExecuteScalarAsync()!;
        }

        Console.WriteLine();
        Console.WriteLine("📊 Database Statistics:");
        Console.WriteLine($"   Movies:              {stats["Movies"],8:N0}");
        Console.WriteLine($"   Genres:              {stats["Genres"],8:N0}");
        Console.WriteLine($"   People:              {stats["People"],8:N0}");
        Console.WriteLine($"   Keywords:            {stats["Keywords"],8:N0}");
        Console.WriteLine($"   Production Companies:{stats["ProductionCompanies"],8:N0}");
        Console.WriteLine();
        Console.WriteLine($"   Movie-Genre Links:   {stats["MovieGenres"],8:N0}");
        Console.WriteLine($"   Cast Entries:        {stats["MovieCast"],8:N0}");
        Console.WriteLine($"   Crew Entries:        {stats["MovieCrew"],8:N0}");
    }

    #region Private Helper Methods

    private List<MovieCsvRecord> ReadMoviesCsv()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null
        };

        using var reader = new StreamReader(_config.MoviesFile);
        using var csv = new CsvReader(reader, config);
        return csv.GetRecords<MovieCsvRecord>().ToList();
    }

    private List<CreditsCsvRecord> ReadCreditsCsv()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null
        };

        using var reader = new StreamReader(_config.CreditsFile);
        using var csv = new CsvReader(reader, config);
        return csv.GetRecords<CreditsCsvRecord>().ToList();
    }

    private async Task<List<int>> ProcessGenresAsync(MovieCsvRecord movie, SqlConnection connection)
    {
        var genreIds = new List<int>();

        if (string.IsNullOrWhiteSpace(movie.GenresJson) || movie.GenresJson == "[]")
            return genreIds;

        try
        {
            var genres = JsonSerializer.Deserialize<List<GenreJson>>(movie.GenresJson);
            if (genres == null) return genreIds;

            foreach (var genre in genres)
            {
                if (_genreMapping.ContainsKey(genre.id))
                {
                    genreIds.Add(_genreMapping[genre.id]);
                    continue;
                }

                // Check if genre exists
                var checkCmd = new SqlCommand(
                    "SELECT Id FROM Genres WHERE TmdbId = @TmdbId", connection);
                checkCmd.Parameters.AddWithValue("@TmdbId", genre.id);
                
                var existingId = await checkCmd.ExecuteScalarAsync();
                if (existingId != null)
                {
                    var dbId = (int)existingId;
                    _genreMapping[genre.id] = dbId;
                    genreIds.Add(dbId);
                }
                else
                {
                    // Insert new genre
                    var insertCmd = new SqlCommand(
                        "INSERT INTO Genres (TmdbId, Name) VALUES (@TmdbId, @Name); SELECT SCOPE_IDENTITY();", 
                        connection);
                    insertCmd.Parameters.AddWithValue("@TmdbId", genre.id);
                    insertCmd.Parameters.AddWithValue("@Name", genre.name);
                    
                    var newId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
                    _genreMapping[genre.id] = newId;
                    genreIds.Add(newId);
                }
            }
        }
        catch (JsonException)
        {
            // Skip invalid JSON
        }

        return genreIds;
    }

    private async Task<List<int>> ProcessKeywordsAsync(MovieCsvRecord movie, SqlConnection connection)
    {
        var keywordIds = new List<int>();

        if (string.IsNullOrWhiteSpace(movie.KeywordsJson) || movie.KeywordsJson == "[]")
            return keywordIds;

        try
        {
            var keywords = JsonSerializer.Deserialize<List<KeywordJson>>(movie.KeywordsJson);
            if (keywords == null) return keywordIds;

            foreach (var keyword in keywords)
            {
                if (_keywordMapping.ContainsKey(keyword.id))
                {
                    keywordIds.Add(_keywordMapping[keyword.id]);
                    continue;
                }

                var checkCmd = new SqlCommand(
                    "SELECT Id FROM Keywords WHERE TmdbId = @TmdbId", connection);
                checkCmd.Parameters.AddWithValue("@TmdbId", keyword.id);
                
                var existingId = await checkCmd.ExecuteScalarAsync();
                if (existingId != null)
                {
                    var dbId = (int)existingId;
                    _keywordMapping[keyword.id] = dbId;
                    keywordIds.Add(dbId);
                }
                else
                {
                    var insertCmd = new SqlCommand(
                        "INSERT INTO Keywords (TmdbId, Name) VALUES (@TmdbId, @Name); SELECT SCOPE_IDENTITY();", 
                        connection);
                    insertCmd.Parameters.AddWithValue("@TmdbId", keyword.id);
                    insertCmd.Parameters.AddWithValue("@Name", keyword.name);
                    
                    var newId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
                    _keywordMapping[keyword.id] = newId;
                    keywordIds.Add(newId);
                }
            }
        }
        catch (JsonException)
        {
            // Skip invalid JSON
        }

        return keywordIds;
    }

    private async Task<List<int>> ProcessProductionCompaniesAsync(MovieCsvRecord movie, SqlConnection connection)
    {
        var companyIds = new List<int>();

        if (string.IsNullOrWhiteSpace(movie.ProductionCompaniesJson) || movie.ProductionCompaniesJson == "[]")
            return companyIds;

        try
        {
            var companies = JsonSerializer.Deserialize<List<ProductionCompanyJson>>(movie.ProductionCompaniesJson);
            if (companies == null) return companyIds;

            foreach (var company in companies)
            {
                if (_companyMapping.ContainsKey(company.id))
                {
                    companyIds.Add(_companyMapping[company.id]);
                    continue;
                }

                var checkCmd = new SqlCommand(
                    "SELECT Id FROM ProductionCompanies WHERE TmdbId = @TmdbId", connection);
                checkCmd.Parameters.AddWithValue("@TmdbId", company.id);
                
                var existingId = await checkCmd.ExecuteScalarAsync();
                if (existingId != null)
                {
                    var dbId = (int)existingId;
                    _companyMapping[company.id] = dbId;
                    companyIds.Add(dbId);
                }
                else
                {
                    var insertCmd = new SqlCommand(
                        "INSERT INTO ProductionCompanies (TmdbId, Name) VALUES (@TmdbId, @Name); SELECT SCOPE_IDENTITY();", 
                        connection);
                    insertCmd.Parameters.AddWithValue("@TmdbId", company.id);
                    insertCmd.Parameters.AddWithValue("@Name", company.name);
                    
                    var newId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
                    _companyMapping[company.id] = newId;
                    companyIds.Add(newId);
                }
            }
        }
        catch (JsonException)
        {
            // Skip invalid JSON
        }

        return companyIds;
    }

    private async Task<int> InsertMovieAsync(MovieCsvRecord movie, SqlConnection connection)
    {
        var sql = @"
            INSERT INTO Movies (
                TmdbId, Title, OriginalTitle, Overview, Tagline,
                ReleaseDate, Runtime, Budget, Revenue, OriginalLanguage,
                Status, Homepage, PosterPath, BackdropPath,
                Popularity, VoteAverage, VoteCount, Adult, Video
            ) VALUES (
                @TmdbId, @Title, @OriginalTitle, @Overview, @Tagline,
                @ReleaseDate, @Runtime, @Budget, @Revenue, @OriginalLanguage,
                @Status, @Homepage, @PosterPath, @BackdropPath,
                @Popularity, @VoteAverage, @VoteCount, @Adult, @Video
            );
            SELECT SCOPE_IDENTITY();";

        var cmd = new SqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@TmdbId", movie.Id);
        cmd.Parameters.AddWithValue("@Title", movie.Title);
        cmd.Parameters.AddWithValue("@OriginalTitle", (object?)movie.OriginalTitle ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Overview", (object?)movie.Overview ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Tagline", (object?)movie.Tagline ?? DBNull.Value);
        
        DateTime? releaseDate = null;
        if (!string.IsNullOrWhiteSpace(movie.ReleaseDate) && 
            DateTime.TryParse(movie.ReleaseDate, out var parsedDate))
        {
            releaseDate = parsedDate;
        }
        cmd.Parameters.AddWithValue("@ReleaseDate", (object?)releaseDate ?? DBNull.Value);
        
        // Convert runtime from decimal to int
        int? runtimeInt = movie.Runtime.HasValue ? (int)Math.Round(movie.Runtime.Value) : null;
        cmd.Parameters.AddWithValue("@Runtime", (object?)runtimeInt ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Budget", (object?)movie.Budget ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Revenue", (object?)movie.Revenue ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@OriginalLanguage", (object?)movie.OriginalLanguage ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Status", (object?)movie.Status ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Homepage", (object?)movie.Homepage ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@PosterPath", (object?)movie.PosterPath ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@BackdropPath", (object?)movie.BackdropPath ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Popularity", (object?)movie.Popularity ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@VoteAverage", (object?)movie.VoteAverage ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@VoteCount", (object?)movie.VoteCount ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Adult", movie.Adult);
        cmd.Parameters.AddWithValue("@Video", movie.Video);

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private async Task LinkMovieGenresAsync(int movieId, List<int> genreIds, SqlConnection connection)
    {
        foreach (var genreId in genreIds)
        {
            var cmd = new SqlCommand(
                "INSERT INTO MovieGenres (MovieId, GenreId) VALUES (@MovieId, @GenreId)", 
                connection);
            cmd.Parameters.AddWithValue("@MovieId", movieId);
            cmd.Parameters.AddWithValue("@GenreId", genreId);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private async Task LinkMovieKeywordsAsync(int movieId, List<int> keywordIds, SqlConnection connection)
    {
        foreach (var keywordId in keywordIds)
        {
            var cmd = new SqlCommand(
                "INSERT INTO MovieKeywords (MovieId, KeywordId) VALUES (@MovieId, @KeywordId)", 
                connection);
            cmd.Parameters.AddWithValue("@MovieId", movieId);
            cmd.Parameters.AddWithValue("@KeywordId", keywordId);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private async Task LinkMovieProductionCompaniesAsync(int movieId, List<int> companyIds, SqlConnection connection)
    {
        foreach (var companyId in companyIds)
        {
            var cmd = new SqlCommand(
                "INSERT INTO MovieProductionCompanies (MovieId, CompanyId) VALUES (@MovieId, @CompanyId)", 
                connection);
            cmd.Parameters.AddWithValue("@MovieId", movieId);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private async Task<int> ProcessCastAsync(int movieId, CreditsCsvRecord credit, SqlConnection connection)
    {
        if (string.IsNullOrWhiteSpace(credit.CastJson) || credit.CastJson == "[]")
            return 0;

        try
        {
            var castList = JsonSerializer.Deserialize<List<CastJson>>(credit.CastJson);
            if (castList == null) return 0;

            int count = 0;
            foreach (var cast in castList.Take(_config.MaxCastMembers))
            {
                // Insert/Get person
                var personId = await GetOrInsertPersonAsync(cast.id, cast.name, cast.gender, cast.profile_path, connection);

                // Insert cast entry
                var cmd = new SqlCommand(@"
                    INSERT INTO MovieCast (MovieId, PersonId, Character, CastOrder)
                    VALUES (@MovieId, @PersonId, @Character, @CastOrder)",
                    connection);
                cmd.Parameters.AddWithValue("@MovieId", movieId);
                cmd.Parameters.AddWithValue("@PersonId", personId);
                cmd.Parameters.AddWithValue("@Character", (object?)cast.character ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CastOrder", cast.order);
                
                await cmd.ExecuteNonQueryAsync();
                count++;
            }

            return count;
        }
        catch (JsonException)
        {
            return 0;
        }
    }

    private async Task<int> ProcessCrewAsync(int movieId, CreditsCsvRecord credit, SqlConnection connection)
    {
        if (string.IsNullOrWhiteSpace(credit.CrewJson) || credit.CrewJson == "[]")
            return 0;

        try
        {
            var crewList = JsonSerializer.Deserialize<List<CrewJson>>(credit.CrewJson);
            if (crewList == null) return 0;

            int count = 0;
            foreach (var crew in crewList.Take(_config.MaxCrewMembers))
            {
                // Insert/Get person
                var personId = await GetOrInsertPersonAsync(crew.id, crew.name, crew.gender, crew.profile_path, connection);

                // Insert crew entry
                var cmd = new SqlCommand(@"
                    INSERT INTO MovieCrew (MovieId, PersonId, Job, Department)
                    VALUES (@MovieId, @PersonId, @Job, @Department)",
                    connection);
                cmd.Parameters.AddWithValue("@MovieId", movieId);
                cmd.Parameters.AddWithValue("@PersonId", personId);
                cmd.Parameters.AddWithValue("@Job", (object?)crew.job ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Department", (object?)crew.department ?? DBNull.Value);
                
                await cmd.ExecuteNonQueryAsync();
                count++;
            }

            return count;
        }
        catch (JsonException)
        {
            return 0;
        }
    }

    private async Task<int> GetOrInsertPersonAsync(int tmdbId, string name, int gender, string? profilePath, SqlConnection connection)
    {
        if (_peopleMapping.ContainsKey(tmdbId))
            return _peopleMapping[tmdbId];

        // Check if exists
        var checkCmd = new SqlCommand("SELECT Id FROM People WHERE TmdbId = @TmdbId", connection);
        checkCmd.Parameters.AddWithValue("@TmdbId", tmdbId);
        
        var existingId = await checkCmd.ExecuteScalarAsync();
        if (existingId != null)
        {
            var dbId = (int)existingId;
            _peopleMapping[tmdbId] = dbId;
            return dbId;
        }

        // Insert new person
        var insertCmd = new SqlCommand(@"
            INSERT INTO People (TmdbId, Name, Gender, ProfilePath)
            VALUES (@TmdbId, @Name, @Gender, @ProfilePath);
            SELECT SCOPE_IDENTITY();",
            connection);
        insertCmd.Parameters.AddWithValue("@TmdbId", tmdbId);
        insertCmd.Parameters.AddWithValue("@Name", name);
        insertCmd.Parameters.AddWithValue("@Gender", gender);
        insertCmd.Parameters.AddWithValue("@ProfilePath", (object?)profilePath ?? DBNull.Value);
        
        var newId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
        _peopleMapping[tmdbId] = newId;
        return newId;
    }

    #endregion
}

