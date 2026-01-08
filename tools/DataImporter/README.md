# GMovie Data Importer

A C# console application that imports the TMDB 5000 Movie Dataset into SQL Server.

## What It Does

This tool:
1. Reads CSV files from the `data/` folder
2. Parses JSON columns (genres, cast, crew, etc.)
3. Normalizes data into relational tables
4. Handles relationships (many-to-many)
5. Shows progress with visual feedback
6. Provides statistics after import

## Requirements

- .NET 8.0 SDK
- SQL Server with GMovieDb database (run db scripts first)
- CSV files in `../../data/` directory

## How to Run

### Step 1: Ensure Database is Created

```bash
cd ../../db
# Run the setup scripts if not done already
```

### Step 2: Download Dataset

Place these files in the `../../data/` folder:
- `tmdb_5000_movies.csv`
- `tmdb_5000_credits.csv`

Download from: https://www.kaggle.com/datasets/tmdb/tmdb-movie-metadata

### Step 3: Configure Connection

Edit `appsettings.json` if your connection string is different.

### Step 4: Run the Importer

```bash
dotnet restore
dotnet run
```

## What Gets Imported

**Tables Populated:**
- Movies (~4,800 records)
- Genres (~20 records)
- People (~50,000+ actors and crew)
- Keywords (~10,000+ keywords)
- ProductionCompanies (~5,000+ companies)
- MovieGenres (relationships)
- MovieCast (top 10 cast per movie)
- MovieCrew (top 20 crew per movie)
- MovieKeywords (relationships)
- MovieProductionCompanies (relationships)

**Import Time:** ~5-10 minutes (depending on hardware)

## Configuration

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "GMovieDb": "Your connection string"
  },
  "ImportSettings": {
    "BatchSize": 100,
    "MaxCastMembers": 10,    // Limit cast per movie
    "MaxCrewMembers": 20     // Limit crew per movie
  }
}
```

## How It Works

### Architecture

```
CSV File → CsvHelper → Parse Records → Parse JSON → Insert to DB
```

### Key Components

1. **Models/**
   - `MovieCsvRecord.cs` - Maps to movies CSV columns
   - `CreditsCsvRecord.cs` - Maps to credits CSV columns
   - JSON models for parsing embedded arrays

2. **Services/**
   - `MovieImporter.cs` - Main import logic
   - Handles caching to avoid duplicate lookups
   - Manages database transactions

3. **Program.cs**
   - Entry point
   - Configuration loading
   - User interaction

### Import Process

```
1. Read movies CSV
   ├─ Parse genres JSON → Insert into Genres table
   ├─ Parse keywords JSON → Insert into Keywords table
   ├─ Parse companies JSON → Insert into ProductionCompanies
   ├─ Insert movie → Movies table
   └─ Create relationships in junction tables

2. Read credits CSV
   ├─ Parse cast JSON → Insert into People table
   ├─ Link to movie → MovieCast table
   ├─ Parse crew JSON → Insert into People table
   └─ Link to movie → MovieCrew table
```

## Troubleshooting

### Error: CSV files not found
- Ensure files are in `../../data/` relative to this project
- Check file names match exactly

### Error: Cannot connect to database
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure GMovieDb database exists

### Error: Duplicate key violation
- Database may already have data
- Drop and recreate database or adjust import logic

## Learning Points

This project demonstrates:
- **CSV Parsing** with CsvHelper
- **JSON Parsing** with System.Text.Json
- **ADO.NET** for database operations
- **Async/Await** patterns
- **Progress reporting** with ShellProgressBar
- **Data normalization** (JSON → Relational)
- **Caching strategies** for performance
- **Error handling** in data import scenarios



