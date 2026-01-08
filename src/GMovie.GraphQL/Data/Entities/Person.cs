namespace GMovie.GraphQL.Data.Entities;

/// <summary>
/// Represents a person (actor or crew member)
/// </summary>
public class Person
{
    public int Id { get; set; }
    public int TmdbId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Gender { get; set; }
    public string? ProfilePath { get; set; }
}

