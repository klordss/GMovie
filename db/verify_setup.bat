@echo off
REM =============================================
REM Verify Database Setup
REM Description: Quick verification script
REM =============================================

echo.
echo ========================================
echo   GMovie Database Verification
echo ========================================
echo.

SET SERVER=localhost
SET USERNAME=sa
SET PASSWORD=YourStrong!Passw0rd

echo Checking database and tables...
echo.

sqlcmd -S %SERVER% -U %USERNAME% -P %PASSWORD% -d GMovieDb -Q "SELECT t.name AS TableName, SUM(p.rows) AS RowCount FROM sys.tables t INNER JOIN sys.partitions p ON t.object_id = p.object_id WHERE p.index_id IN (0,1) GROUP BY t.name ORDER BY t.name;"

echo.
echo ========================================
echo   Verification Complete
echo ========================================
echo.

pause

