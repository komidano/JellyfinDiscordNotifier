@echo off
REM Install Windows App SDK Runtime
REM This script installs the Windows App SDK 1.8 runtime which is required for JellyfinDiscordNotifier

setlocal enabledelayedexpansion

echo.
echo ========================================
echo Windows App SDK Runtime Installer
echo ========================================
echo.

REM Check if running as administrator
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: This script must be run as Administrator!
    echo.
    echo Please:
    echo 1. Right-click on this batch file
    echo 2. Select "Run as administrator"
    pause
    exit /b 1
)

echo Checking for Windows App SDK 1.8...
echo.

REM Try to register/install Windows App SDK
REM This PowerShell command will either register an existing installation or provide clear feedback
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "try { ^
        Add-AppxPackage -RegisterByFamilyName -MainPackage 'Microsoft.WindowsAppRuntime.1.8_8wekyb3d8bbwe' -ErrorAction Stop; ^
        Write-Host 'SUCCESS: Windows App SDK is now registered!'; ^
        exit 0; ^
    } catch { ^
        Write-Host 'WARNING: Could not auto-register Windows App SDK'; ^
        Write-Host 'You may need to install it manually from:'; ^
        Write-Host 'https://github.com/microsoft/WindowsAppSDK/releases'; ^
        exit 1; ^
    }"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo Installation successful!
    echo ========================================
    echo.
    echo Windows App SDK 1.8 runtime is now installed.
    echo You can now run JellyfinDiscordNotifier.exe
    echo.
    pause
) else (
    echo.
    echo ========================================
    echo Installation requires manual steps
    echo ========================================
    echo.
    echo Please visit: https://github.com/microsoft/WindowsAppSDK/releases
    echo Download: WindowsAppRuntimeInstall_x64.exe (version 1.8.x)
    echo Run the installer and restart your computer.
    echo.
    pause
)

endlocal
