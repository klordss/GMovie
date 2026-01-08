-- =============================================
-- Script: Create Tables
-- Description: Creates all tables for the GMovie schema
-- =============================================

USE GMovieDb;
GO

-- =============================================
-- Table: Movies
-- Description: Stores main movie information
-- =============================================
CREATE TABLE Movies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TmdbId INT NOT NULL UNIQUE,                    -- Original TMDB ID from dataset
    Title NVARCHAR(500) NOT NULL,
    OriginalTitle NVARCHAR(500),
    Overview NVARCHAR(MAX),                        -- Movie description/plot
    Tagline NVARCHAR(500),
    ReleaseDate DATE,
    Runtime INT,                                   -- Duration in minutes
    Budget DECIMAL(18,2),                          -- Movie budget
    Revenue DECIMAL(18,2),                         -- Box office revenue
    OriginalLanguage NVARCHAR(10),                 -- ISO language code (en, es, etc.)
    Status NVARCHAR(50),                           -- Released, Post Production, etc.
    Homepage NVARCHAR(500),                        -- Official movie website
    PosterPath NVARCHAR(500),                      -- Path to poster image
    BackdropPath NVARCHAR(500),                    -- Path to backdrop image
    Popularity DECIMAL(10,3),                      -- Popularity score from TMDB
    VoteAverage DECIMAL(3,1),                      -- Average rating (0-10)
    VoteCount INT,                                 -- Number of votes
    Adult BIT DEFAULT 0,                           -- Is adult content
    Video BIT DEFAULT 0,                           -- Is video
    CreatedAt DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 DEFAULT GETUTCDATE(),
    
    -- Indexes will be created in separate script
    INDEX IX_Movies_Title NONCLUSTERED (Title),
    INDEX IX_Movies_ReleaseDate NONCLUSTERED (ReleaseDate),
    INDEX IX_Movies_Popularity NONCLUSTERED (Popularity DESC)
);
GO

PRINT 'Movies table created.';
GO

-- =============================================
-- Table: Genres
-- Description: Lookup table for movie genres
-- =============================================
CREATE TABLE Genres (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TmdbId INT NOT NULL UNIQUE,                    -- TMDB genre ID
    Name NVARCHAR(100) NOT NULL UNIQUE,
    
    INDEX IX_Genres_Name NONCLUSTERED (Name)
);
GO

PRINT 'Genres table created.';
GO

-- =============================================
-- Table: MovieGenres
-- Description: Many-to-many relationship between Movies and Genres
-- =============================================
CREATE TABLE MovieGenres (
    MovieId INT NOT NULL,
    GenreId INT NOT NULL,
    
    PRIMARY KEY (MovieId, GenreId),
    
    CONSTRAINT FK_MovieGenres_Movies 
        FOREIGN KEY (MovieId) REFERENCES Movies(Id) ON DELETE CASCADE,
    CONSTRAINT FK_MovieGenres_Genres 
        FOREIGN KEY (GenreId) REFERENCES Genres(Id) ON DELETE CASCADE
);
GO

PRINT 'MovieGenres table created.';
GO

-- =============================================
-- Table: People
-- Description: Stores actors and crew members
-- =============================================
CREATE TABLE People (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TmdbId INT NOT NULL UNIQUE,                    -- TMDB person ID
    Name NVARCHAR(200) NOT NULL,
    Gender INT,                                    -- 0=Not specified, 1=Female, 2=Male, 3=Non-binary
    ProfilePath NVARCHAR(500),                     -- Path to profile image
    
    INDEX IX_People_Name NONCLUSTERED (Name)
);
GO

PRINT 'People table created.';
GO

-- =============================================
-- Table: MovieCast
-- Description: Links actors to movies with character information
-- =============================================
CREATE TABLE MovieCast (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MovieId INT NOT NULL,
    PersonId INT NOT NULL,
    Character NVARCHAR(500),                       -- Character name played
    CastOrder INT,                                 -- Order in credits (0 = lead role)
    
    CONSTRAINT FK_MovieCast_Movies 
        FOREIGN KEY (MovieId) REFERENCES Movies(Id) ON DELETE CASCADE,
    CONSTRAINT FK_MovieCast_People 
        FOREIGN KEY (PersonId) REFERENCES People(Id) ON DELETE CASCADE,
    
    INDEX IX_MovieCast_Movie NONCLUSTERED (MovieId),
    INDEX IX_MovieCast_Person NONCLUSTERED (PersonId),
    INDEX IX_MovieCast_Order NONCLUSTERED (MovieId, CastOrder)
);
GO

PRINT 'MovieCast table created.';
GO

-- =============================================
-- Table: MovieCrew
-- Description: Links crew members to movies with job information
-- =============================================
CREATE TABLE MovieCrew (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MovieId INT NOT NULL,
    PersonId INT NOT NULL,
    Job NVARCHAR(200),                             -- Director, Producer, Writer, etc.
    Department NVARCHAR(200),                      -- Directing, Production, Writing, etc.
    
    CONSTRAINT FK_MovieCrew_Movies 
        FOREIGN KEY (MovieId) REFERENCES Movies(Id) ON DELETE CASCADE,
    CONSTRAINT FK_MovieCrew_People 
        FOREIGN KEY (PersonId) REFERENCES People(Id) ON DELETE CASCADE,
    
    INDEX IX_MovieCrew_Movie NONCLUSTERED (MovieId),
    INDEX IX_MovieCrew_Person NONCLUSTERED (PersonId),
    INDEX IX_MovieCrew_Job NONCLUSTERED (Job)
);
GO

PRINT 'MovieCrew table created.';
GO

-- =============================================
-- Table: ProductionCompanies
-- Description: Movie production companies
-- =============================================
CREATE TABLE ProductionCompanies (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TmdbId INT NOT NULL UNIQUE,
    Name NVARCHAR(300) NOT NULL,
    
    INDEX IX_ProductionCompanies_Name NONCLUSTERED (Name)
);
GO

PRINT 'ProductionCompanies table created.';
GO

-- =============================================
-- Table: MovieProductionCompanies
-- Description: Many-to-many relationship
-- =============================================
CREATE TABLE MovieProductionCompanies (
    MovieId INT NOT NULL,
    CompanyId INT NOT NULL,
    
    PRIMARY KEY (MovieId, CompanyId),
    
    CONSTRAINT FK_MovieProductionCompanies_Movies 
        FOREIGN KEY (MovieId) REFERENCES Movies(Id) ON DELETE CASCADE,
    CONSTRAINT FK_MovieProductionCompanies_Companies 
        FOREIGN KEY (CompanyId) REFERENCES ProductionCompanies(Id) ON DELETE CASCADE
);
GO

PRINT 'MovieProductionCompanies table created.';
GO

-- =============================================
-- Table: Keywords
-- Description: Movie keywords for categorization
-- =============================================
CREATE TABLE Keywords (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TmdbId INT NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    
    INDEX IX_Keywords_Name NONCLUSTERED (Name)
);
GO

PRINT 'Keywords table created.';
GO

-- =============================================
-- Table: MovieKeywords
-- Description: Many-to-many relationship
-- =============================================
CREATE TABLE MovieKeywords (
    MovieId INT NOT NULL,
    KeywordId INT NOT NULL,
    
    PRIMARY KEY (MovieId, KeywordId),
    
    CONSTRAINT FK_MovieKeywords_Movies 
        FOREIGN KEY (MovieId) REFERENCES Movies(Id) ON DELETE CASCADE,
    CONSTRAINT FK_MovieKeywords_Keywords 
        FOREIGN KEY (KeywordId) REFERENCES Keywords(Id) ON DELETE CASCADE
);
GO

PRINT 'MovieKeywords table created.';
GO

PRINT 'All tables created successfully!';
PRINT 'Total tables: 11';
GO



