# JellyfinDiscordNotifier - Release Build Instructions

## ?? IMPORTANT: System Requirements

Before running the application, you **MUST** install these on your machine:

1. **.NET 8 Desktop Runtime** - https://dotnet.microsoft.com/download/dotnet/8.0
2. **Windows App SDK 1.8** - https://github.com/microsoft/WindowsAppSDK/releases

**Without these, the app will NOT run.**

See `INSTALLATION_GUIDE.md` for detailed installation instructions.

## Building the Release Version

### Prerequisites
- .NET 8 SDK installed on your **development machine**
- Visual Studio 2022 or later (or just the .NET SDK)

### Build Steps

1. **Open a terminal/PowerShell in the project directory**

2. **Build in Release mode:**
```bash
dotnet build -c Release
```

3. **The executable will be at:**
```
JellyfinDiscordNotifier/bin/x64/Release/net8.0-windows10.0.19041.0/win-x64/JellyfinDiscordNotifier.exe
```

## Running the Application

### Prerequisites for Running
You must have these installed BEFORE running:
- **.NET 8 Desktop Runtime** (Required)
- **Windows App SDK 1.8 Runtime** (Required)

### Step 1: Install Requirements

Run this to install Windows App SDK (as Administrator):
```powershell
Add-AppxPackage -RegisterByFamilyName -MainPackage "Microsoft.WindowsAppRuntime.1.8_8wekyb3d8bbwe"
```

Or use the batch script (run as Administrator):
```
install-windows-app-sdk.bat
```

### Step 2: Run the Application

**Option 1: Direct Execution**
```bash
.\JellyfinDiscordNotifier\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\JellyfinDiscordNotifier.exe
```

**Option 2: Using the Batch File (Recommended)**
```bash
./run.bat
```

This will show helpful error messages if something is missing.

## Supported Operating Systems
- Windows 10 (build 19041 or later)
- Windows 11 (all versions)

## System Requirements

| Component | Requirement |
|-----------|------------|
| Operating System | Windows 10/11 |
| .NET 8 Desktop Runtime | **REQUIRED** |
| Windows App SDK 1.8 | **REQUIRED** |
| RAM | 512 MB minimum |
| Disk Space | 100 MB free |

## Configuration

First time you run the application:
1. Enter your Jellyfin server URL (e.g., `http://192.168.1.100:8096`)
2. Enter your Jellyfin API key
3. Enter your Discord webhook URL
4. Click "Save" to validate settings
5. Click "Start" to begin monitoring

## Features

- ? Monitor multiple Jellyfin libraries
- ? Send Discord notifications for new items
- ? Track playback status changes
- ? Configurable polling interval
- ? File logging support
- ? Save settings locally

## Troubleshooting

### Error: "Class not registered (0x80040154)"

**This means Windows App SDK is not installed or not registered.**

Fix:
1. Download Windows App SDK 1.8 installer from: https://github.com/microsoft/WindowsAppSDK/releases
2. Run the installer
3. Restart your computer
4. Try running the app again

Or use the automated batch script:
```
install-windows-app-sdk.bat
```

### Error: ".NET not found"

**This means .NET 8 Desktop Runtime is not installed.**

Fix:
1. Download from: https://dotnet.microsoft.com/download/dotnet/8.0
2. Install the **Desktop Runtime** (not SDK)
3. Restart your computer

### App won't start at all

1. **Check Windows Event Viewer:**
   - Press `Windows + R`
   - Type `eventvwr`
   - Look under `Windows Logs > Application` for error details

2. **Try running as Administrator:**
   - Right-click the `.exe` file
   - Select "Run as administrator"

3. **Verify .NET installation:**
   - Open PowerShell and run: `dotnet --version`
   - Should show version 8.0.x or higher

## Distributing the Application

### Option 1: Minimal Distribution (Recommended)
1. Share the `win-x64` folder with users
2. Include `INSTALLATION_GUIDE.md` with setup instructions
3. Include `run.bat` for easy launching

Users must install .NET 8 and Windows App SDK themselves (one-time setup).

### Option 2: Self-Contained Package
To create a fully standalone executable (large file ~200MB+):

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishAot=false
```

Users still need Windows App SDK, but not .NET 8.

## Support

For issues:
1. Read `INSTALLATION_GUIDE.md` completely
2. Check the application logs in `%APPDATA%\JellyfinDiscordNotifier\Logs`
3. Check Windows Event Viewer for detailed errors
4. Report on GitHub: https://github.com/komidano/JellyfinDiscordNotifier/issues
