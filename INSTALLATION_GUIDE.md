# JellyfinDiscordNotifier - Installation Guide

## Quick Start

### Step 1: Install .NET 8 Desktop Runtime
This is **REQUIRED** for the application to run.

1. Download from: https://dotnet.microsoft.com/download/dotnet/8.0
2. Click "Download .NET Desktop Runtime" (Windows x64 if you're on 64-bit Windows)
3. Run the installer and follow the prompts
4. **Restart your computer after installation**

### Step 2: Install Windows App SDK Runtime
This is **REQUIRED** for the WinUI 3 interface to work.

**Option A: Automatic Installation (Recommended)**
Run this PowerShell command as Administrator:
```powershell
Add-AppxPackage -RegisterByFamilyName -MainPackage "Microsoft.WindowsAppRuntime.1.8_8wekyb3d8bbwe"
```

**Option B: Manual Installation**
1. Download from: https://github.com/microsoft/WindowsAppSDK/releases
2. Look for "WindowsAppRuntimeInstall_x64.exe" in version 1.8.x
3. Run the installer
4. **Restart your computer**

### Step 3: Run the Application
After both installations are complete and you've restarted:

1. Navigate to the application folder
2. Double-click `JellyfinDiscordNotifier.exe`
3. Or use `run.bat` for better error reporting

## Troubleshooting

### "Class not registered (0x80040154)" Error

This means Windows App SDK is not installed or not registered properly.

**Fix:**
```powershell
# Run as Administrator
Add-AppxPackage -RegisterByFamilyName -MainPackage "Microsoft.WindowsAppRuntime.1.8_8wekyb3d8bbwe"
```

If that doesn't work:
1. Uninstall Windows App SDK (if installed)
2. Download the latest Windows App SDK 1.8.x installer from https://github.com/microsoft/WindowsAppSDK/releases
3. Run the installer
4. Restart your computer
5. Try running the app again

### ".NET not found" Error

Install .NET 8 Desktop Runtime from https://dotnet.microsoft.com/download/dotnet/8.0

### App won't start at all

1. **Check Windows Event Viewer:**
   - Press `Windows + R`
   - Type `eventvwr`
   - Navigate to `Windows Logs > Application`
   - Look for errors from the past few minutes

2. **Try running as Administrator:**
   - Right-click `JellyfinDiscordNotifier.exe`
   - Select "Run as administrator"

3. **Verify installations:**
   - Open PowerShell and run: `dotnet --version`
   - Should show 8.0.x or higher
   - If not, .NET 8 is not installed

## System Requirements

| Component | Requirement |
|-----------|------------|
| Operating System | Windows 10 (build 19041+) or Windows 11 |
| .NET 8 Desktop Runtime | Required |
| Windows App SDK 1.8 | Required |
| RAM | 512 MB minimum |
| Disk Space | 100 MB free |

## Verification

To verify everything is installed correctly, open PowerShell and run:

```powershell
# Check .NET installation
dotnet --version

# Check if Windows App SDK is installed
Add-AppxPackage -RegisterByFamilyName -MainPackage "Microsoft.WindowsAppRuntime.1.8_8wekyb3d8bbwe" -ErrorAction SilentlyContinue
Write-Host "Windows App SDK check completed"
```

You should see:
- .NET version 8.0.x or higher
- No errors from the Windows App SDK command

## Support

If you're still having issues after following these steps:

1. Enable file logging in the app for detailed diagnostics
2. Check the log files in `%APPDATA%\JellyfinDiscordNotifier\Logs`
3. Report the error on GitHub: https://github.com/komidano/JellyfinDiscordNotifier/issues

## For Developers

To create a fully self-contained package that includes the Windows App SDK runtime, use:

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishAot=false
```

This will create a larger executable (~500MB+) with all dependencies included.
