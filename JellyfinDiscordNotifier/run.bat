@echo off
REM Jellyfin Discord Notifier Launcher
REM This batch file runs the application with proper error handling and dependency checking

setlocal enabledelayedexpansion

REM Get the directory where this batch file is located
set SCRIPT_DIR=%~dp0
set APP_NAME=JellyfinDiscordNotifier.exe
set APP_PATH=%SCRIPT_DIR%bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\%APP_NAME%

REM Check if the executable exists
if not exist "%APP_PATH%" (
    echo Error: Application executable not found at:
    echo %APP_PATH%
    echo.
    echo Please ensure the application has been built in Release mode.
    echo Run: dotnet build -c Release
    pause
    exit /b 1
)

REM Try to run the application
echo Starting JellyfinDiscordNotifier...
echo.

"%APP_PATH%"

REM If the app crashed, show error
if errorlevel 1 (
    echo.
    echo ========================================
    echo Application Error
    echo ========================================
    echo.
    echo Exit Code: %errorlevel%
    echo.
    echo This could be due to:
    echo 1. Missing .NET 8 Desktop Runtime
    echo 2. Missing Windows App SDK runtime
    echo.
    echo To fix:
    echo   1. Install .NET 8 Desktop Runtime from:
    echo      https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    echo   2. Install Windows App SDK from:
    echo      https://github.com/microsoft/WindowsAppSDK/releases
    echo      (Look for version 1.8.x)
    echo.
    echo   3. Restart your computer
    echo.
    echo Check Windows Event Viewer for detailed error information:
    echo   - Press Windows + R
    echo   - Type: eventvwr
    echo   - Look in: Windows Logs ^> Application
    echo.
    pause
)

endlocal
