@echo off
setlocal EnableExtensions
cd /d "%~dp0"
dotnet watch --project src/Takt.Ec run
exit /b %ERRORLEVEL%
