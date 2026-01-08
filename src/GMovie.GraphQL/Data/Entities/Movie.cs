namespace GMovie.GraphQL.Data.Entities;

/// <summary>
/// Represents a movie entity from the database
/// </summary>
public class Movie
{
    public int Id { get; set; }
    public int TmdbId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public string? Overview { get; set; }
    public string? Tagline { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public int? Runtime { get; set; }
    public long? Budget { get; set; }
    public long? Revenue { get; set; }
    public string? OriginalLanguage { get; set; }
    public string? Status { get; set; }
    public string? Homepage { get; set; }
    public string? PosterPath { get; set; }
    public string? BackdropPath { get; set; }
    public decimal? Popularity { get; set; }
    public decimal? VoteAverage { get; set; }
    public int? VoteCount { get; set; }
    public bool Adult { get; set; }
    public bool Video { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public List<Genre> Genres { get; set; } = new();
    public List<CastMember> Cast { get; set; } = new();
    public List<CrewMember> Crew { get; set; } = new();
}

