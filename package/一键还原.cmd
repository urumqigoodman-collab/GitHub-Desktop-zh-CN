@echo off
setlocal EnableExtensions DisableDelayedExpansion
"%~dp0DesktopZh.exe" Restore
set "result=%errorlevel%"
echo.
pause
exit /b %result%