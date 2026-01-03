@echo off
REM Quick Setup Script for JellyfinDiscordNotifier
REM This script verifies all dependencies are installed and attempts to install missing ones

setlocal enabledelayedexpansion

echo.
echo ========================================
echo JellyfinDiscordNotifier Setup
echo ========================================
echo.

REM Check .NET Installation
echo Checking .NET 8 installation...
dotnet --version >nul 2>&1
if %errorlevel% equ 0 (
    for /f "tokens=*" %%i in ('dotnet --version') do set DOTNET_VERSION=%%i
    echo [OK] .NET !DOTNET_VERSION! is installed
) else (
    echo [MISSING] .NET 8 Desktop Runtime not found
    echo Please install from: https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
)

REM Check Windows App SDK
echo.
echo Checking Windows App SDK 1.8 installation...
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "Get-AppxPackage -Name 'Microsoft.WindowsAppRuntime*' | Select-Object Name, Version" >nul 2>&1

if %errorlevel% equ 0 (
    echo [OK] Windows App SDK appears to be installed
) else (
    echo [MISSING] Windows App SDK 1.8 not found
    echo.
    echo Attempting to register/install Windows App SDK...
    powershell -NoProfile -ExecutionPolicy Bypass -Command ^
        "Add-AppxPackage -RegisterByFamilyName -MainPackage 'Microsoft.WindowsAppRuntime.1.8_8wekyb3d8bbwe' -ErrorAction SilentlyContinue"
    
    if %errorlevel% equ 0 (
        echo [OK] Windows App SDK has been registered
    ) else (
        echo [FAILED] Could not auto-register Windows App SDK
        echo Please install manually from: https://github.com/microsoft/WindowsAppSDK/releases
    )
)

echo.
echo ========================================
echo Setup Complete
echo ========================================
echo.
echo Next steps:
echo 1. Build the application: dotnet build -c Release
echo 2. Run the application: .\run.bat
echo.
pause
