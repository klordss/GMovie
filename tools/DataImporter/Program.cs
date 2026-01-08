using DataImporter.Models;
using DataImporter.Services;
using System.Text.Json;

namespace DataImporter;

/// <summary>
/// Main entry point for the TMDB Movie Data Importer
/// This tool imports movie data from Kaggle's TMDB 5000 dataset into SQL Server
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        PrintBanner();

        try
        {
            // Load configuration from appsettings.json
            var config = LoadConfiguration();
            
            Console.WriteLine("📋 Configuration:");
            Console.WriteLine($"   Database: {config.ConnectionString.Split(';')[0]}");
            Console.WriteLine($"   Movies CSV: {config.MoviesFile}");
            Console.WriteLine($"   Credits CSV: {config.CreditsFile}");
            Console.WriteLine();

            // Verify files exist
            if (!File.Exists(config.MoviesFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ ERROR: Movies file not found: {config.MoviesFile}");
                Console.WriteLine();
                Console.WriteLine("📥 Please download the dataset from:");
                Console.WriteLine("   https://www.kaggle.com/datasets/tmdb/tmdb-movie-metadata");
                Console.WriteLine();
                Console.WriteLine("   Extract and place the CSV files in the 'data' folder:");
                Console.WriteLine("   - data/tmdb_5000_movies.csv");
                Console.WriteLine("   - data/tmdb_5000_credits.csv");
                Console.ResetColor();
                return;
            }

            if (!File.Exists(config.CreditsFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ ERROR: Credits file not found: {config.CreditsFile}");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("✅ CSV files found!");
            Console.WriteLine();
            Console.WriteLine("🚀 Starting import...");
            Console.WriteLine();

            // Create importer service
            var importer = new MovieImporter(config);

            // Step 1: Import movies
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine("STEP 1: Importing Movies");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            var movieCount = await importer.ImportMoviesAsync();
            Console.WriteLine($"✅ Imported {movieCount} movies");
            Console.WriteLine();

            // Step 2: Import cast and crew
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine("STEP 2: Importing Cast & Crew");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            var (castCount, crewCount) = await importer.ImportCreditsAsync();
            Console.WriteLine($"✅ Imported {castCount} cast members and {crewCount} crew members");
            Console.WriteLine();

            // Step 3: Show statistics
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.WriteLine("IMPORT COMPLETE! 🎉");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            await importer.PrintStatisticsAsync();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ ERROR: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.WriteLine("✅ Import process completed.");
    }

    private static ImportConfig LoadConfiguration()
    {
        var jsonString = File.ReadAllText("appsettings.json");
        var doc = JsonDocument.Parse(jsonString);
        
        var root = doc.RootElement;
        var connectionString = root.GetProperty("ConnectionStrings").GetProperty("GMovieDb").GetString()!;
        var moviesFile = root.GetProperty("DataFiles").GetProperty("MoviesFile").GetString()!;
        var creditsFile = root.GetProperty("DataFiles").GetProperty("CreditsFile").GetString()!;
        var batchSize = root.GetProperty("ImportSettings").GetProperty("BatchSize").GetInt32();
        var maxCast = root.GetProperty("ImportSettings").GetProperty("MaxCastMembers").GetInt32();
        var maxCrew = root.GetProperty("ImportSettings").GetProperty("MaxCrewMembers").GetInt32();

        return new ImportConfig
        {
            ConnectionString = connectionString,
            MoviesFile = moviesFile,
            CreditsFile = creditsFile,
            BatchSize = batchSize,
            MaxCastMembers = maxCast,
            MaxCrewMembers = maxCrew
        };
    }

    private static void PrintBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
╔═══════════════════════════════════════════════════════════╗
║                                                           ║
║        🎬  GMOVIE DATA IMPORTER  🎬                       ║
║                                                           ║
║        TMDB 5000 Movie Dataset → SQL Server               ║
║                                                           ║
╚═══════════════════════════════════════════════════════════╝
        ");
        Console.ResetColor();
    }
}


