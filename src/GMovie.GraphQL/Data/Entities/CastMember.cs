namespace GMovie.GraphQL.Data.Entities;

/// <summary>
/// Represents a cast member (actor) in a movie
/// </summary>
public class CastMember
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int PersonId { get; set; }
    public string Character { get; set; } = string.Empty;
    public int CastOrder { get; set; }
    
    // Navigation properties
    public Person? Person { get; set; }
}

