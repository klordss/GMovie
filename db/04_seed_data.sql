-- =============================================
-- Script: Seed Sample Data
-- Description: Inserts sample data for testing (optional)
-- Note: This is just for testing the schema. 
--       Real data will be imported from Kaggle CSV files.
-- =============================================

USE GMovieDb;
GO

-- Insert sample genres (these match TMDB genres)
SET IDENTITY_INSERT Genres ON;
INSERT INTO Genres (Id, TmdbId, Name) VALUES
(1, 28, 'Action'),
(2, 12, 'Adventure'),
(3, 16, 'Animation'),
(4, 35, 'Comedy'),
(5, 80, 'Crime'),
(6, 99, 'Documentary'),
(7, 18, 'Drama'),
(8, 10751, 'Family'),
(9, 14, 'Fantasy'),
(10, 36, 'History'),
(11, 27, 'Horror'),
(12, 10402, 'Music'),
(13, 9648, 'Mystery'),
(14, 10749, 'Romance'),
(15, 878, 'Science Fiction'),
(16, 10770, 'TV Movie'),
(17, 53, 'Thriller'),
(18, 10752, 'War'),
(19, 37, 'Western');
SET IDENTITY_INSERT Genres OFF;
GO

PRINT 'Sample genres inserted.';
GO

-- Insert a sample movie (The Shawshank Redemption)
SET IDENTITY_INSERT Movies ON;
INSERT INTO Movies (
    Id, TmdbId, Title, OriginalTitle, Overview, Tagline,
    ReleaseDate, Runtime, Budget, Revenue,
    OriginalLanguage, Status, VoteAverage, VoteCount,
    Popularity, Adult, Video
) VALUES (
    1, 278, 'The Shawshank Redemption', 'The Shawshank Redemption',
    'Framed in the 1940s for the double murder of his wife and her lover, upstanding banker Andy Dufresne begins a new life at the Shawshank prison, where he puts his accounting skills to work for an amoral warden. During his long stretch in prison, Dufresne comes to be admired by the other inmates -- including an older prisoner named Red -- for his integrity and unquenchable sense of hope.',
    'Fear can hold you prisoner. Hope can set you free.',
    '1994-09-23', 142, 25000000, 28341469,
    'en', 'Released', 8.7, 26000, 85.0, 0, 0
);
SET IDENTITY_INSERT Movies OFF;
GO

-- Link movie to genres
INSERT INTO MovieGenres (MovieId, GenreId) VALUES
(1, 7),  -- Drama
(1, 5);  -- Crime
GO

-- Insert sample people
SET IDENTITY_INSERT People ON;
INSERT INTO People (Id, TmdbId, Name, Gender) VALUES
(1, 504, 'Tim Robbins', 2),
(2, 192, 'Morgan Freeman', 2),
(3, 7467, 'Frank Darabont', 2);
SET IDENTITY_INSERT People OFF;
GO

-- Insert cast
INSERT INTO MovieCast (MovieId, PersonId, Character, CastOrder) VALUES
(1, 1, 'Andy Dufresne', 0),
(1, 2, 'Ellis Boyd ''Red'' Redding', 1);
GO

-- Insert crew
INSERT INTO MovieCrew (MovieId, PersonId, Job, Department) VALUES
(1, 3, 'Director', 'Directing'),
(1, 3, 'Screenplay', 'Writing');
GO

PRINT 'Sample movie data inserted.';
GO

-- Verify data
SELECT 
    m.Title,
    m.ReleaseDate,
    m.VoteAverage,
    STRING_AGG(g.Name, ', ') as Genres
FROM Movies m
LEFT JOIN MovieGenres mg ON m.Id = mg.MovieId
LEFT JOIN Genres g ON mg.GenreId = g.Id
GROUP BY m.Title, m.ReleaseDate, m.VoteAverage;
GO

PRINT 'Sample data seeding complete!';
PRINT 'You can now test queries or proceed with CSV import.';
GO



