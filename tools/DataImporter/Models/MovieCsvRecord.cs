using CsvHelper.Configuration.Attributes;

namespace DataImporter.Models;

/// <summary>
/// Represents a row from the tmdb_5000_movies.csv file
/// Note: Some columns contain JSON data that needs to be parsed
/// </summary>
public class MovieCsvRecord
{
    [Name("id")]
    public int Id { get; set; }

    [Name("title")]
    public string Title { get; set; } = string.Empty;

    [Name("original_title")]
    public string? OriginalTitle { get; set; }

    [Name("overview")]
    public string? Overview { get; set; }

    [Name("tagline")]
    public string? Tagline { get; set; }

    [Name("release_date")]
    public string? ReleaseDate { get; set; }

    [Name("runtime")]
    public decimal? Runtime { get; set; }

    [Name("budget")]
    public long? Budget { get; set; }

    [Name("revenue")]
    public long? Revenue { get; set; }

    [Name("original_language")]
    public string? OriginalLanguage { get; set; }

    [Name("status")]
    public string? Status { get; set; }

    [Name("homepage")]
    public string? Homepage { get; set; }

    [Name("poster_path")]
    [Optional]
    public string? PosterPath { get; set; }

    [Name("backdrop_path")]
    [Optional]
    public string? BackdropPath { get; set; }

    [Name("popularity")]
    public decimal? Popularity { get; set; }

    [Name("vote_average")]
    public decimal? VoteAverage { get; set; }

    [Name("vote_count")]
    public int? VoteCount { get; set; }

    [Name("adult")]
    [Optional]
    public bool Adult { get; set; }

    [Name("video")]
    [Optional]
    public bool Video { get; set; }

    // JSON columns that need parsing
    [Name("genres")]
    public string? GenresJson { get; set; }

    [Name("keywords")]
    public string? KeywordsJson { get; set; }

    [Name("production_companies")]
    public string? ProductionCompaniesJson { get; set; }
}

/// <summary>
/// Represents a genre from the JSON array in the CSV
/// Example: [{"id": 28, "name": "Action"}, {"id": 12, "name": "Adventure"}]
/// </summary>
public class GenreJson
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
}

/// <summary>
/// Represents a keyword from the JSON array
/// </summary>
public class KeywordJson
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
}

/// <summary>
/// Represents a production company from the JSON array
/// </summary>
public class ProductionCompanyJson
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
}


