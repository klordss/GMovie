# GMovie Database Scripts

This folder contains all SQL Server database scripts for the GMovie project.

## Files Overview

- `01_create_database.sql` - Creates the GMovieDb database
- `02_create_tables.sql` - Creates all tables with relationships
- `03_create_indexes.sql` - Adds indexes for performance
- `04_seed_data.sql` - (Optional) Sample data for testing
- `connection_string.txt` - Your SQL Server connection string

## Execution Order

### Option 1: Automatic Setup (Recommended) ⭐

Simply run the batch script:

```bash
setup_database.bat
```

This will automatically execute all SQL scripts in order.

### Option 2: Manual Execution

Run the scripts in numerical order in SSMS:

1. Execute 01_create_database.sql
2. Execute 02_create_tables.sql
3. Execute 03_create_indexes.sql
4. Execute 04_seed_data.sql (optional)
5. Execute test_queries.sql (verification)

## Batch Scripts

- `setup_database.bat` - Main setup script (creates everything)
- `verify_setup.bat` - Verify database and tables exist
- `drop_database.bat` - Drop database (USE WITH CAUTION!)

## Database Schema

**Tables:**
- `Movies` - Main movie information
- `Genres` - Genre lookup table
- `MovieGenres` - Many-to-many relationship
- `People` - Actors and crew members
- `MovieCast` - Actors in movies
- `MovieCrew` - Crew members for movies

## Next Steps

After creating the schema, we'll import the Kaggle TMDB dataset.

