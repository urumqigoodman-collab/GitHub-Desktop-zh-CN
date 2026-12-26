@echo off
setlocal EnableExtensions DisableDelayedExpansion
"%~dp0DesktopZh.exe" Install
set "result=%errorlevel%"
echo.
pause
exit /b %result%