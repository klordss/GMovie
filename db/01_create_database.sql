-- =============================================
-- Script: Create GMovieDb Database
-- Description: Creates the main database for GMovie project
-- =============================================

USE master;
GO

-- Drop database if exists (for clean slate)
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'GMovieDb')
BEGIN
    ALTER DATABASE GMovieDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GMovieDb;
    PRINT 'Existing GMovieDb database dropped.';
END
GO

-- Create new database
CREATE DATABASE GMovieDb
GO

USE GMovieDb;
GO

PRINT 'GMovieDb database created successfully!';
GO



