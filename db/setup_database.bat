@echo off
REM =============================================
REM GMovie Database Setup Script
REM Description: Automatically executes all SQL scripts
REM =============================================

echo.
echo ========================================
echo   GMovie Database Setup
echo ========================================
echo.

REM Set SQL Server connection parameters
SET SERVER=localhost
SET AUTH_MODE=SQL
SET USERNAME=sa
SET PASSWORD=YourStrong!Passw0rd

REM Uncomment below for Windows Authentication
REM SET AUTH_MODE=Windows

echo Server: %SERVER%
echo Authentication: %AUTH_MODE%
echo.

REM Check if sqlcmd is available
where sqlcmd >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: sqlcmd not found!
    echo Please install SQL Server Command Line Utilities
    echo Download from: https://aka.ms/sqlcmd
    pause
    exit /b 1
)

echo [1/5] Creating GMovieDb database...
if "%AUTH_MODE%"=="Windows" (
    sqlcmd -S %SERVER% -E -i "01_create_database.sql" -b
) else (
    sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -i "01_create_database.sql" -b
)
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Failed to create database!
    pause
    exit /b 1
)
echo     ✓ Database created successfully
echo.

echo [2/5] Creating tables...
if "%AUTH_MODE%"=="Windows" (
    sqlcmd -S %SERVER% -E -d GMovieDb -i "02_create_tables.sql" -b
) else (
    sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -d GMovieDb -i "02_create_tables.sql" -b
)
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Failed to create tables!
    pause
    exit /b 1
)
echo     ✓ Tables created successfully
echo.

echo [3/5] Creating indexes...
if "%AUTH_MODE%"=="Windows" (
    sqlcmd -S %SERVER% -E -d GMovieDb -i "03_create_indexes.sql" -b
) else (
    sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -d GMovieDb -i "03_create_indexes.sql" -b
)
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Failed to create indexes!
    pause
    exit /b 1
)
echo     ✓ Indexes created successfully
echo.

echo [4/5] Seeding sample data (optional)...
if "%AUTH_MODE%"=="Windows" (
    sqlcmd -S %SERVER% -E -d GMovieDb -i "04_seed_data.sql" -b
) else (
    sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -d GMovieDb -i "04_seed_data.sql" -b
)
if %ERRORLEVEL% NEQ 0 (
    echo WARNING: Failed to seed data (this is optional)
) else (
    echo     ✓ Sample data inserted successfully
)
echo.

echo [5/5] Running test queries...
if "%AUTH_MODE%"=="Windows" (
    sqlcmd -S %SERVER% -E -d GMovieDb -i "test_queries.sql" -b
) else (
    sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -d GMovieDb -i "test_queries.sql" -b
)
if %ERRORLEVEL% NEQ 0 (
    echo WARNING: Test queries failed
) else (
    echo     ✓ Test queries executed successfully
)
echo.

echo ========================================
echo   Setup Complete! ✓
echo ========================================
echo.
echo Database: GMovieDb
echo Tables Created: 11
echo Status: Ready for data import
echo.
echo Next Steps:
echo   1. Download Kaggle TMDB dataset
echo   2. Run CSV import script
echo   3. Start building GraphQL backend
echo.

pause

