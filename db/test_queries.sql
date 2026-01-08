-- =============================================
-- Test Queries for GMovieDb
-- Description: Sample queries to verify database structure
-- =============================================

USE GMovieDb;
GO

-- =============================================
-- 1. Get all tables and row counts
-- =============================================
SELECT 
    t.name AS TableName,
    SUM(p.rows) AS RowCount
FROM sys.tables t
INNER JOIN sys.partitions p ON t.object_id = p.object_id
WHERE p.index_id IN (0,1)
GROUP BY t.name
ORDER BY t.name;
GO

-- =============================================
-- 2. Get database statistics
-- =============================================
SELECT * FROM vw_MovieStatistics;
GO

-- =============================================
-- 3. Get movies with their genres
-- =============================================
SELECT TOP 10
    m.Title,
    m.ReleaseDate,
    m.VoteAverage,
    STRING_AGG(g.Name, ', ') WITHIN GROUP (ORDER BY g.Name) as Genres
FROM Movies m
LEFT JOIN MovieGenres mg ON m.Id = mg.MovieId
LEFT JOIN Genres g ON mg.GenreId = g.Id
GROUP BY m.Id, m.Title, m.ReleaseDate, m.VoteAverage
ORDER BY m.Popularity DESC;
GO

-- =============================================
-- 4. Get movies with cast (top 3 actors)
-- =============================================
SELECT TOP 10
    m.Title,
    m.ReleaseDate,
    STRING_AGG(p.Name, ', ') WITHIN GROUP (ORDER BY mc.CastOrder) as TopCast
FROM Movies m
LEFT JOIN MovieCast mc ON m.Id = mc.MovieId AND mc.CastOrder < 3
LEFT JOIN People p ON mc.PersonId = p.Id
GROUP BY m.Id, m.Title, m.ReleaseDate
ORDER BY m.Popularity DESC;
GO

-- =============================================
-- 5. Get movies by director
-- =============================================
SELECT TOP 10
    m.Title,
    p.Name as Director,
    m.ReleaseDate,
    m.VoteAverage
FROM Movies m
INNER JOIN MovieCrew mc ON m.Id = mc.MovieId AND mc.Job = 'Director'
INNER JOIN People p ON mc.PersonId = p.Id
ORDER BY m.VoteAverage DESC;
GO

-- =============================================
-- 6. Get genre distribution
-- =============================================
SELECT 
    g.Name as Genre,
    COUNT(mg.MovieId) as MovieCount,
    AVG(m.VoteAverage) as AvgRating
FROM Genres g
LEFT JOIN MovieGenres mg ON g.Id = mg.GenreId
LEFT JOIN Movies m ON mg.MovieId = m.Id
GROUP BY g.Id, g.Name
ORDER BY MovieCount DESC;
GO

-- =============================================
-- 7. Top rated movies (minimum 100 votes)
-- =============================================
SELECT TOP 20
    m.Title,
    m.ReleaseDate,
    m.VoteAverage,
    m.VoteCount,
    m.Popularity
FROM Movies m
WHERE m.VoteCount >= 100
ORDER BY m.VoteAverage DESC, m.VoteCount DESC;
GO

-- =============================================
-- 8. Search movies by title (example)
-- =============================================
DECLARE @SearchTerm NVARCHAR(100) = 'Star';
SELECT TOP 10
    m.Title,
    m.ReleaseDate,
    m.VoteAverage
FROM Movies m
WHERE m.Title LIKE '%' + @SearchTerm + '%'
ORDER BY m.Popularity DESC;
GO

PRINT 'Test queries executed successfully!';
GO



