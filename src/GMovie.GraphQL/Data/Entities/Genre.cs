namespace GMovie.GraphQL.Data.Entities;

/// <summary>
/// Represents a movie genre
/// </summary>
public class Genre
{
    public int Id { get; set; }
    public int TmdbId { get; set; }
    public string Name { get; set; } = string.Empty;
}

