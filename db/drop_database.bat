@echo off
REM =============================================
REM Drop GMovieDb Database
REM Description: Removes the database (USE WITH CAUTION!)
REM =============================================

echo.
echo ========================================
echo   WARNING: DROP DATABASE
echo ========================================
echo.
echo This will DELETE the GMovieDb database
echo and ALL its data!
echo.

SET /P CONFIRM="Are you sure? Type YES to confirm: "

if /I NOT "%CONFIRM%"=="YES" (
    echo.
    echo Operation cancelled.
    pause
    exit /b 0
)

SET SERVER=localhost
SET USERNAME=sa
SET PASSWORD=YourStrong!Passw0rd

echo.
echo Dropping GMovieDb database...

sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -Q "USE master; IF EXISTS (SELECT name FROM sys.databases WHERE name = 'GMovieDb') BEGIN ALTER DATABASE GMovieDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE GMovieDb; END"

if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Failed to drop database!
    pause
    exit /b 1
)

echo.
echo ✓ Database dropped successfully
echo.

pause

