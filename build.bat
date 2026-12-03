@echo off
setlocal
cd /d "%~dp0"

dotnet build SpeedyPathsPresets.sln -c Release --nologo
if errorlevel 1 exit /b %errorlevel%

endlocal
