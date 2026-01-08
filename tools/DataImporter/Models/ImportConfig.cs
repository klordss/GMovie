namespace DataImporter.Models;

/// <summary>
/// Configuration for the import process
/// </summary>
public class ImportConfig
{
    public string ConnectionString { get; set; } = string.Empty;
    public string MoviesFile { get; set; } = string.Empty;
    public string CreditsFile { get; set; } = string.Empty;
    public int BatchSize { get; set; } = 100;
    public int MaxCastMembers { get; set; } = 10;
    public int MaxCrewMembers { get; set; } = 20;
}


