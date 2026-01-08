-- =============================================
-- Script: Create Additional Indexes
-- Description: Creates performance indexes for common queries
-- =============================================

USE GMovieDb;
GO

-- =============================================
-- Full-Text Search Indexes (Optional but recommended)
-- Uncomment if you want advanced text search capabilities
-- =============================================

/*
-- Enable full-text search on the database
IF NOT EXISTS (SELECT * FROM sys.fulltext_catalogs WHERE name = 'GMovieCatalog')
BEGIN
    CREATE FULLTEXT CATALOG GMovieCatalog AS DEFAULT;
    PRINT 'Full-text catalog created.';
END
GO

-- Full-text index on Movies for searching titles and overviews
CREATE FULLTEXT INDEX ON Movies(Title, Overview)
    KEY INDEX PK__Movies__3214EC070123456789
    WITH STOPLIST = SYSTEM;
GO

PRINT 'Full-text indexes created.';
GO
*/

-- =============================================
-- Composite Indexes for Common Queries
-- =============================================

-- Search movies by release year and rating
CREATE NONCLUSTERED INDEX IX_Movies_ReleaseYear_Rating 
ON Movies(ReleaseDate, VoteAverage DESC)
INCLUDE (Title, Popularity);
GO

-- Filter by language and date
CREATE NONCLUSTERED INDEX IX_Movies_Language_Date 
ON Movies(OriginalLanguage, ReleaseDate DESC);
GO

-- Popular movies query optimization
CREATE NONCLUSTERED INDEX IX_Movies_Popular 
ON Movies(Popularity DESC, VoteAverage DESC)
INCLUDE (Title, PosterPath, ReleaseDate)
WHERE VoteCount > 10; -- Only index movies with meaningful votes
GO

PRINT 'Performance indexes created successfully!';
GO

-- =============================================
-- View: Movie Statistics
-- =============================================
CREATE VIEW vw_MovieStatistics AS
SELECT 
    COUNT(*) as TotalMovies,
    AVG(VoteAverage) as AverageRating,
    AVG(CAST(Budget as BIGINT)) as AverageBudget,
    AVG(CAST(Revenue as BIGINT)) as AverageRevenue,
    MIN(ReleaseDate) as OldestMovie,
    MAX(ReleaseDate) as NewestMovie
FROM Movies
WHERE ReleaseDate IS NOT NULL;
GO

PRINT 'Views created.';
GO

-- =============================================
-- View: Movies with Genre Count
-- =============================================
CREATE VIEW vw_MoviesWithGenreCount AS
SELECT 
    m.Id,
    m.Title,
    m.ReleaseDate,
    m.VoteAverage,
    m.Popularity,
    COUNT(mg.GenreId) as GenreCount
FROM Movies m
LEFT JOIN MovieGenres mg ON m.Id = mg.MovieId
GROUP BY m.Id, m.Title, m.ReleaseDate, m.VoteAverage, m.Popularity;
GO

PRINT 'All indexes and views created successfully!';
GO


