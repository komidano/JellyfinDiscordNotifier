# JellyfinDiscordNotifier

A Windows desktop application that monitors your Jellyfin media server and sends real-time Discord notifications when new content is added or playback status changes.

![WinUI 3](https://img.shields.io/badge/WinUI-3-0078D4?logo=microsoft)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4)
![License](https://img.shields.io/badge/License-MIT-green)

## Features

? **Real-time Monitoring**
- Monitor multiple Jellyfin libraries simultaneously
- Instant notifications when new items are added
- Track playback status changes (play, pause, start)

?? **Media Integration**
- Works with Movies, TV Shows, Music, and more
- Selective library monitoring (choose which libraries to watch)
- Automatic library detection from your Jellyfin server

?? **Discord Integration**
- Beautiful Discord webhook notifications
- Customizable notification formatting
- Direct Discord channel messages

?? **Flexible Configuration**
- Configurable polling intervals (5+ seconds)
- Optional user filtering (monitor specific users)
- Save and validate settings before starting
- Settings persist between sessions

?? **Logging & Debugging**
- Real-time activity log in the UI
- Optional file logging to disk
- Customizable log directory
- Detailed error messages for troubleshooting

## System Requirements

| Component | Requirement |
|-----------|------------|
| **OS** | Windows 10 (build 19041+) or Windows 11 |
| **.NET 8 Desktop Runtime** | Required |
| **Windows App SDK 1.8** | Required |
| **RAM** | 512 MB minimum |
| **Disk Space** | 100 MB |

## Installation

### Prerequisites

Before you can run JellyfinDiscordNotifier, install these dependencies:

1. **[.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)** (Required)
   - Download the Desktop Runtime for Windows x64
   - Run the installer

2. **[Windows App SDK 1.8](https://github.com/microsoft/WindowsAppSDK/releases)** (Required)
   - Download `WindowsAppRuntimeInstall_x64.exe` (version 1.8.x)
   - Run the installer
   - **Restart your computer after installing**

### Quick Setup

1. Run the setup script to verify installations:
   ```bash
   setup.bat
   ```

2. Build the application:
   ```bash
   dotnet build -c Release
   ```

3. Run the application:
   ```bash
   ./run.bat
   ```

For detailed setup instructions, see [INSTALLATION_GUIDE.md](INSTALLATION_GUIDE.md).

## Getting Started

### 1. Prepare Your Jellyfin API Key

1. Log in to your Jellyfin server
2. Go to **Dashboard > Users > [Your User] > API Keys**
3. Create a new API key and copy it

### 2. Create a Discord Webhook

1. In Discord, open your server settings
2. Navigate to **Integrations > Webhooks**
3. Click **New Webhook**
4. Name it "JellyfinNotifier"
5. Select the channel where notifications will appear
6. Click **Copy Webhook URL**

### 3. Configure the Application

1. Launch **JellyfinDiscordNotifier.exe**
2. Enter your settings:
   - **Jellyfin Server URL**: e.g., `http://192.168.1.100:8096`
   - **API Key**: Paste your API key
   - **Discord Webhook URL**: Paste your webhook URL
   - **Poll Interval**: How often to check (default: 30 seconds)
   - **User ID** (optional): Leave empty to monitor all users

3. Click **Save** to validate your settings
4. Click **Start** to begin monitoring

### 4. Select Libraries

When you click **Start**, a dialog appears where you can:
- ? Select which libraries to monitor
- ? Deselect libraries you want to ignore
- ? Start watching your selected libraries

## Usage

### Main Controls

| Button | Function |
|--------|----------|
| **Save** | Save settings and validate connections |
| **Test** | Send a test message to Discord |
| **Refresh Now** | Manually check for new items |
| **Start** | Begin monitoring selected libraries |
| **Stop** | Stop the watcher |

### Log Display

The application displays a real-time log of all activities:
- New items detected
- Playback changes
- Discord notifications sent
- Connection errors

### File Logging

1. Toggle **Save Logs to File**
2. Click **Choose...** to select a log directory
3. Logs are saved with timestamps in the selected folder

## Discord Notifications

### New Item Added
```
New Addition: Movie Title
```

### Playback Events
```
Jellyfin Playback
started playing TV Show S01E01
```

## Troubleshooting

### "Class not registered (0x80040154)"
Windows App SDK is not installed or registered.

**Fix:**
```powershell
# Run as Administrator
Add-AppxPackage -RegisterByFamilyName -MainPackage "Microsoft.WindowsAppRuntime.1.8_8wekyb3d8bbwe"
```

Or download the installer from: https://github.com/microsoft/WindowsAppSDK/releases

### ".NET not found"
.NET 8 Desktop Runtime is not installed.

**Fix:** Download from https://dotnet.microsoft.com/download/dotnet/8.0

### App won't connect to Jellyfin
1. Verify your Jellyfin URL is correct (include `http://` or `https://`)
2. Check that your API key is valid
3. Ensure your Jellyfin server is running and accessible
4. Try clicking **Test** to validate settings

### Discord notifications not sending
1. Verify your webhook URL is correct
2. Ensure the Discord channel still exists
3. Check that the webhook hasn't been deleted
4. Try clicking **Test** to validate the webhook

### Can't find my Jellyfin API Key
1. Log in to your Jellyfin web interface
2. Go to Dashboard
3. Select your user profile
4. Click **API Keys**
5. Generate a new key if needed

### Log file permission denied
1. Choose a different log directory you have write access to
2. Try `C:\Users\YourUsername\Documents`
3. Or run the app as Administrator

## Building from Source

### Prerequisites
- Visual Studio 2022 or .NET 8 SDK
- Windows 10/11

### Build Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/komidano/JellyfinDiscordNotifier.git
   cd JellyfinDiscordNotifier
   ```

2. Build in Debug mode:
   ```bash
   dotnet build
   ```

3. Build in Release mode:
   ```bash
   dotnet build -c Release
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

## Configuration Files

Settings are saved to Windows Application Data:
```
%APPDATA%\JellyfinDiscordNotifier\
```

Logs (if file logging is enabled):
```
%APPDATA%\JellyfinDiscordNotifier\Logs\
```

## Performance

- **Memory Usage**: ~100-200 MB
- **CPU Usage**: Minimal (polling interval dependent)
- **Network**: One request per poll interval + Discord webhook

## Supported Jellyfin Content Types

- Movies
- TV Shows
- Music (Albums, Artists, Songs)
- Photos
- Playlists
- And any other Jellyfin content type

## Limitations

- Requires Windows 10/11
- Only monitors Jellyfin (no Emby support)
- Single application instance per machine
- Polling-based monitoring (not real-time events)

## Support & Issues

- **GitHub Issues**: https://github.com/komidano/JellyfinDiscordNotifier/issues
- **Jellyfin Community**: https://jellyfin.org/
- **Discord Server**: https://discord.gg/jellyfin

## Contributing

Contributions are welcome! Please feel free to:
- Report bugs
- Suggest features
- Submit pull requests

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Changelog

### Version 1.0.0 (Initial Release)
- ? Monitor Jellyfin libraries
- ? Discord webhook notifications
- ? Playback tracking
- ? Multi-library support
- ? File logging
- ? Settings persistence

## FAQ

**Q: Does this support Emby?**
A: No, this is specifically for Jellyfin. Emby has different APIs.

**Q: Can I monitor multiple Jellyfin servers?**
A: Currently, one server at a time. You can run multiple instances by creating separate user accounts.

**Q: What happens if Jellyfin goes offline?**
A: The app will log connection errors and continue trying at the configured interval.

**Q: Can I change the notification format?**
A: Currently, the format is fixed. Custom formatting may be added in future versions.

**Q: Is my API key secure?**
A: Your API key is stored in Windows Application Data. It's not transmitted anywhere except to your Jellyfin server and stored locally.

**Q: Can I run this on a server/headless system?**
A: No, this is a desktop GUI application. Consider using alternative tools for server deployment.

## Technical Details

- **Framework**: .NET 8
- **UI Framework**: WinUI 3
- **Language**: C# 12
- **Architecture**: Multi-threaded polling with background worker

## Acknowledgments

- [Jellyfin Project](https://jellyfin.org/) - Amazing open-source media server
- [WinUI 3](https://github.com/microsoft/microsoft-ui-xaml) - Modern Windows UI framework
- [Discord](https://discord.com/) - For the Webhook API

---

Made with ?? for Jellyfin lovers
