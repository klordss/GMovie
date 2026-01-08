using CsvHelper.Configuration.Attributes;

namespace DataImporter.Models;

/// <summary>
/// Represents a row from the tmdb_5000_credits.csv file
/// Contains JSON arrays for cast and crew
/// </summary>
public class CreditsCsvRecord
{
    [Name("movie_id")]
    public int MovieId { get; set; }

    [Name("title")]
    public string Title { get; set; } = string.Empty;

    // JSON columns
    [Name("cast")]
    public string? CastJson { get; set; }

    [Name("crew")]
    public string? CrewJson { get; set; }
}

/// <summary>
/// Represents a cast member from the JSON array
/// Example: {"cast_id": 14, "character": "Woody (voice)", "credit_id": "52fe4284c3a36847f8024f95", 
///           "gender": 2, "id": 31, "name": "Tom Hanks", "order": 0}
/// </summary>
public class CastJson
{
    public int cast_id { get; set; }
    public string character { get; set; } = string.Empty;
    public string credit_id { get; set; } = string.Empty;
    public int gender { get; set; }
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public int order { get; set; }
    public string? profile_path { get; set; }
}

/// <summary>
/// Represents a crew member from the JSON array
/// Example: {"credit_id": "52fe4284c3a36847f8024f49", "department": "Directing", 
///           "gender": 2, "id": 7879, "job": "Director", "name": "John Lasseter"}
/// </summary>
public class CrewJson
{
    public string credit_id { get; set; } = string.Empty;
    public string department { get; set; } = string.Empty;
    public int gender { get; set; }
    public int id { get; set; }
    public string job { get; set; } = string.Empty;
    public string name { get; set; } = string.Empty;
    public string? profile_path { get; set; }
}

