# GMovie Data Directory

This folder should contain the Kaggle TMDB 5000 Movie Dataset CSV files.

## Required Files

Download the dataset from Kaggle:
**https://www.kaggle.com/datasets/tmdb/tmdb-movie-metadata**

After downloading and extracting, place these two files here:

- `tmdb_5000_movies.csv` (~900 KB)
- `tmdb_5000_credits.csv` (~5.5 MB)

## File Structure Expected

```
data/
├── README.md (this file)
├── tmdb_5000_movies.csv
└── tmdb_5000_credits.csv
```

## Dataset Information

**Movies File Contains:**
- 4,803 movies
- Columns: id, title, budget, revenue, genres (JSON), keywords (JSON), etc.

**Credits File Contains:**
- Cast and crew information for each movie
- Columns: movie_id, title, cast (JSON array), crew (JSON array)

## How to Download

### Option 1: Manual Download (Easiest)
1. Go to: https://www.kaggle.com/datasets/tmdb/tmdb-movie-metadata
2. Click the "Download" button (requires Kaggle account - free)
3. Extract the ZIP file
4. Copy both CSV files to this directory

### Option 2: Kaggle API (If you have API credentials)
```bash
# Install Kaggle CLI
pip install kaggle

# Download dataset
kaggle datasets download -d tmdb/tmdb-movie-metadata

# Extract
unzip tmdb-movie-metadata.zip -d data/
```

## Next Steps

After placing the CSV files here, run the data importer:

```bash
cd tools/DataImporter
dotnet run
```



