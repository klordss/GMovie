namespace GMovie.GraphQL.Data.Entities;

/// <summary>
/// Represents a crew member (director, writer, producer, etc.) in a movie
/// </summary>
public class CrewMember
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int PersonId { get; set; }
    public string Job { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    
    // Navigation properties
    public Person? Person { get; set; }
}

