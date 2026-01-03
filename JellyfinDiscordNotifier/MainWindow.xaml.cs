using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;
using JellyfinDiscordNotifier.Services;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace JellyfinDiscordNotifier
{
    /// <summary>
    /// Main application window.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public JellyfinWatcher? _watcher;
        private CancellationTokenSource? _cts;
        private bool _logToFile = false;
        private StreamWriter? _logFileWriter;
        private readonly object _logFileLock = new object();
        private string _logDirectory = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            var values = ApplicationData.Current.LocalSettings.Values;
            if (values.TryGetValue("JellyfinBaseUrl", out var baseUrl) && baseUrl is string s1)
                JellyfinBaseUrlTextBox.Text = s1;
            if (values.TryGetValue("JellyfinApiKey", out var apiKey) && apiKey is string s2)
                JellyfinApiKeyBox.Password = s2;
            if (values.TryGetValue("JellyfinUserId", out var userId) && userId is string s3)
                JellyfinUserIdTextBox.Text = s3;
            if (values.TryGetValue("DiscordWebhook", out var webhook) && webhook is string s4)
                DiscordWebhookTextBox.Text = s4;
            if (values.TryGetValue("PollInterval", out var interval) && interval is string si)
                PollIntervalTextBox.Text = si;
            if (values.TryGetValue("LogToFile", out var logToFile) && logToFile is bool b)
                LogToFileToggle.IsOn = b;
            if (values.TryGetValue("LogDirectory", out var logDir) && logDir is string logDirStr)
            {
                _logDirectory = logDirStr;
                UpdateLogDirectoryDisplay();
            }
            else
            {
                _logDirectory = GetDefaultLogDirectory();
                UpdateLogDirectoryDisplay();
            }
        }

        private string GetDefaultLogDirectory()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "JellyfinDiscordNotifier",
                "Logs");
        }

        private void UpdateLogDirectoryDisplay()
        {
            LogDirectoryTextBlock.Text = _logDirectory;
        }

        private async void ChooseLogDirectoryButton_Click(object sender, RoutedEventArgs e)
        {
            var picker = new FolderPicker();
            picker.FileTypeFilter.Add("*");
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;

            var hwnd = WindowNative.GetWindowHandle(this);
            InitializeWithWindow.Initialize(picker, hwnd);

            var folder = await picker.PickSingleFolderAsync();
            if (folder != null)
            {
                _logDirectory = folder.Path;
                var values = ApplicationData.Current.LocalSettings.Values;
                values["LogDirectory"] = _logDirectory;
                
                UpdateLogDirectoryDisplay();
                Log($"Log directory changed to: {_logDirectory}");

                if (_logToFile)
                {
                    CloseLogFile();
                    InitializeLogFile();
                }
            }
        }

        private void LogToFileToggle_Toggled(object sender, RoutedEventArgs e)
        {
            _logToFile = LogToFileToggle.IsOn;
            var values = ApplicationData.Current.LocalSettings.Values;
            values["LogToFile"] = _logToFile;

            if (_logToFile)
            {
                InitializeLogFile();
                Log("File logging enabled.");
            }
            else
            {
                CloseLogFile();
                Log("File logging disabled.");
            }
        }

        private void InitializeLogFile()
        {
            try
            {
                lock (_logFileLock)
                {
                    CloseLogFileLocked();

                    Directory.CreateDirectory(_logDirectory);

                    var logFileName = $"log_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
                    var logFilePath = Path.Combine(_logDirectory, logFileName);

                    _logFileWriter = new StreamWriter(logFilePath, append: true)
                    {
                        AutoFlush = true
                    };

                    _logFileWriter.WriteLine($"=== Log started at {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
                }
            }
            catch (Exception ex)
            {
                Log($"Failed to initialize log file: {ex.Message}");
                _logToFile = false;
                _ = DispatcherQueue.TryEnqueue(() => LogToFileToggle.IsOn = false);
            }
        }

        private void CloseLogFile()
        {
            lock (_logFileLock)
            {
                CloseLogFileLocked();
            }
        }

        private void CloseLogFileLocked()
        {
            if (_logFileWriter != null)
            {
                try
                {
                    _logFileWriter.WriteLine($"=== Log ended at {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
                    _logFileWriter.Dispose();
                }
                catch { }
                finally
                {
                    _logFileWriter = null;
                }
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var values = ApplicationData.Current.LocalSettings.Values;
            values["JellyfinBaseUrl"] = JellyfinBaseUrlTextBox.Text.Trim();
            values["JellyfinApiKey"] = JellyfinApiKeyBox.Password;
            values["JellyfinUserId"] = JellyfinUserIdTextBox.Text.Trim();
            values["DiscordWebhook"] = DiscordWebhookTextBox.Text.Trim();
            values["PollInterval"] = PollIntervalTextBox.Text.Trim();

            Log("Settings saved.");
            StatusTextBlock.Text = "Settings saved";

            var baseUrl = JellyfinBaseUrlTextBox.Text.Trim();
            var apiKey = JellyfinApiKeyBox.Password;
            var webhook = DiscordWebhookTextBox.Text.Trim();

            var result = await ValidateSettingsAsync(baseUrl, apiKey, webhook).ConfigureAwait(false);

            _ = DispatcherQueue.TryEnqueue(async () =>
            {
                var dialog = new ContentDialog
                {
                    Title = result.IsValid ? "Settings valid" : "Settings invalid",
                    Content = new TextBlock
                    {
                        Text = string.Join(Environment.NewLine, result.Messages),
                        TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap
                    },
                    CloseButtonText = "OK",
                    XamlRoot = this.Content.XamlRoot
                };

                if (result.IsValid)
                    StatusTextBlock.Text = "Settings valid";
                else
                    StatusTextBlock.Text = "Settings invalid";

                await dialog.ShowAsync();
            });
        }

        private async Task<(bool IsValid, List<string> Messages)> ValidateSettingsAsync(string baseUrl, string apiKey, string webhook)
        {
            var messages = new List<string>();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                messages.Add("Jellyfin Base URL is empty.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                messages.Add("Jellyfin API key is empty.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(webhook))
            {
                messages.Add("Discord webhook URL is empty.");
                isValid = false;
            }

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri) || baseUri == null || (baseUri.Scheme != Uri.UriSchemeHttp && baseUri.Scheme != Uri.UriSchemeHttps))
            {
                messages.Add("Jellyfin Base URL is not a valid HTTP/HTTPS URL.");
                isValid = false;
            }

            if (!Uri.TryCreate(webhook, UriKind.Absolute, out var webhookUri) || webhookUri == null)
            {
                messages.Add("Discord Webhook URL is not a valid URL.");
                isValid = false;
            }

            if (!isValid)
                return (false, messages);

            using var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(8) };

            try
            {
                var jellyfinCheckUri = new Uri(baseUri!, "/Users");
                using var req = new HttpRequestMessage(HttpMethod.Get, jellyfinCheckUri);
                req.Headers.Add("X-Emby-Token", apiKey);
                using var resp = await http.SendAsync(req, CancellationToken.None).ConfigureAwait(false);

                if (resp.IsSuccessStatusCode)
                {
                    messages.Add("Jellyfin: reachable and API key accepted.");
                }
                else if (resp.StatusCode == HttpStatusCode.Unauthorized || resp.StatusCode == HttpStatusCode.Forbidden)
                {
                    messages.Add($"Jellyfin: server reachable but API key was rejected (HTTP {(int)resp.StatusCode}).");
                    isValid = false;
                }
                else
                {
                    messages.Add($"Jellyfin: unexpected response (HTTP {(int)resp.StatusCode}).");
                    isValid = false;
                }
            }
            catch (Exception ex)
            {
                messages.Add($"Jellyfin: error contacting server: {ex.Message}");
                isValid = false;
            }

            try
            {
                using var resp = await http.GetAsync(webhookUri).ConfigureAwait(false);
                if (resp.IsSuccessStatusCode || resp.StatusCode == HttpStatusCode.MethodNotAllowed)
                {
                    messages.Add("Discord webhook: reachable (GET returned " + (int)resp.StatusCode + ").");
                }
                else
                {
                    messages.Add($"Discord webhook: unexpected response (HTTP {(int)resp.StatusCode}).");
                    isValid = false;
                }
            }
            catch (Exception ex)
            {
                messages.Add($"Discord webhook: error contacting endpoint: {ex.Message}");
                isValid = false;
            }

            return (isValid, messages);
        }

        private async void TestButton_Click(object sender, RoutedEventArgs e)
        {
            string webhook = DiscordWebhookTextBox.Text.Trim();
            if (string.IsNullOrEmpty(webhook))
            {
                Log("Please enter a Discord webhook URL to test.");
                StatusTextBlock.Text = "Test failed";
                return;
            }

            StatusTextBlock.Text = "Sending test...";
            try
            {
                using DiscordNotifier notifier = new DiscordNotifier(webhook);
                _ = notifier.NotifyAsync("JellyfinNotifier test", "This is a test message from JellyfinDiscordNotifier.").ConfigureAwait(false);
                Log("Test message sent to Discord.");
                _ = DispatcherQueue.TryEnqueue(() => StatusTextBlock.Text = "Test succeeded");
            }
            catch (Exception ex)
            {
                Log($"Test failed: {ex.Message}");
                _ = DispatcherQueue.TryEnqueue(() => StatusTextBlock.Text = "Test failed");
            }
        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            string baseUrl = JellyfinBaseUrlTextBox.Text.Trim();
            string apiKey = JellyfinApiKeyBox.Password;
            string userId = JellyfinUserIdTextBox.Text.Trim();
            string webhook = DiscordWebhookTextBox.Text.Trim();

            if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(webhook))
            {
                Log("Fill Jellyfin URL, API key and Discord webhook before starting.");
                StatusTextBlock.Text = "Invalid configuration";
                return;
            }

            if (string.IsNullOrEmpty(userId))
            {
                Log("Note: User ID is empty, will monitor all users.");
            }

            if (!int.TryParse(PollIntervalTextBox.Text.Trim(), out var intervalSeconds) || intervalSeconds < 5)
            {
                intervalSeconds = 30;
                PollIntervalTextBox.Text = "30";
            }

            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;
            StatusTextBlock.Text = "Loading libraries...";

            _cts = new CancellationTokenSource();

            try
            {
                var selectedLibraries = await ShowLibrarySelectionDialog(baseUrl, apiKey).ConfigureAwait(false);
                
                if (selectedLibraries == null || selectedLibraries.Count == 0)
                {
                    Log("No libraries selected. Starting watcher cancelled.");
                    StatusTextBlock.Text = "Cancelled";
                    StartButton.IsEnabled = true;
                    StopButton.IsEnabled = false;
                    _cts?.Dispose();
                    return;
                }

                Log($"Selected {selectedLibraries.Count} library/libraries to monitor.");
                var discordNotifier = new DiscordNotifier(webhook);
                _watcher = new JellyfinWatcher(baseUrl, apiKey, userId, intervalSeconds, discordNotifier, Log, selectedLibraries);

                Task.Run(async () =>
                {
                    try
                    {
                        if (_watcher != null)
                        {
                            await _watcher.StartAsync(_cts.Token).ConfigureAwait(false);
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        Log("Watcher stopped.");
                    }
                    catch (Exception ex)
                    {
                        Log($"Watcher error: {ex.Message}");
                    }
                    finally
                    {
                        _ = DispatcherQueue.TryEnqueue(() =>
                        {
                            StartButton.IsEnabled = true;
                            StopButton.IsEnabled = false;
                            StatusTextBlock.Text = "Stopped";
                        });
                    }
                });

                StatusTextBlock.Text = "Running";
                Log("Watcher started.");
            }
            catch (Exception ex)
            {
                Log($"Error starting watcher: {ex.Message}");
                StatusTextBlock.Text = "Error";
                StartButton.IsEnabled = true;
                StopButton.IsEnabled = false;
                _cts?.Dispose();
            }
        }

        private async Task<List<string>?> ShowLibrarySelectionDialog(string baseUrl, string apiKey)
        {
            var libraries = await FetchJellyfinLibrariesAsync(baseUrl, apiKey).ConfigureAwait(false);
            
            if (libraries == null || libraries.Count == 0)
            {
                Log("No libraries found on Jellyfin server.");
                return null;
            }

            var selectedLibraries = new List<string>();
            var tcs = new TaskCompletionSource<List<string>>();
            
            _ = DispatcherQueue.TryEnqueue(async () =>
            {
                try
                {
                    var stackPanel = new StackPanel { Spacing = 8, Padding = new Thickness(16) };
                    
                    foreach (var library in libraries)
                    {
                        var checkBox = new CheckBox
                        {
                            Content = library.Name,
                            Tag = library.Id,
                            IsChecked = true
                        };
                        stackPanel.Children.Add(checkBox);
                    }

                    var dialog = new ContentDialog
                    {
                        Title = "Select Libraries to Monitor",
                        Content = new ScrollViewer { Content = stackPanel, MaxHeight = 400 },
                        PrimaryButtonText = "Start Monitoring",
                        CloseButtonText = "Cancel",
                        XamlRoot = this.Content.XamlRoot
                    };

                    var result = await dialog.ShowAsync();

                    if (result == ContentDialogResult.Primary)
                    {
                        foreach (CheckBox checkBox in stackPanel.Children)
                        {
                            if (checkBox.IsChecked == true)
                            {
                                selectedLibraries.Add((string)checkBox.Tag);
                            }
                        }
                    }

                    tcs.SetResult(selectedLibraries.Count > 0 ? selectedLibraries : null);
                }
                catch (Exception ex)
                {
                    Log($"Error in library selection dialog: {ex.Message}");
                    tcs.SetResult(null);
                }
            });

            return await tcs.Task.ConfigureAwait(false);
        }

        private async Task<List<JellyfinLibrary>?> FetchJellyfinLibrariesAsync(string baseUrl, string apiKey)
        {
            try
            {
                using var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(8) };
                http.DefaultRequestHeaders.Add("X-Emby-Token", apiKey);

                // Try to get the system info to understand the server structure
                var sysUri = new Uri(new Uri(baseUrl), "/System/Info");
                Log($"Checking Jellyfin system info: {sysUri}");
                using var sysResp = await http.GetAsync(sysUri).ConfigureAwait(false);
                
                // Endpoint 1: Try /Playlists (some Jellyfin versions use this)
                var playlistUri = new Uri(new Uri(baseUrl), "/Playlists?limit=0");
                Log($"Attempting endpoint 1: {playlistUri}");
                using var playlistResp = await http.GetAsync(playlistUri).ConfigureAwait(false);

                if (playlistResp.IsSuccessStatusCode)
                {
                    var content = await playlistResp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    try
                    {
                        var result = JsonSerializer.Deserialize<JellyfinItemsResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        
                        if (result?.Items != null && result.Items.Count > 0)
                        {
                            var libraries = result.Items
                                .Where(i => i.Name != null)
                                .Select(i => new JellyfinLibrary { Id = i.Id, Name = i.Name })
                                .ToList();

                            Log($"Found {libraries.Count} libraries via Playlists endpoint");
                            return libraries;
                        }
                    }
                    catch { }
                }

                // Endpoint 2: Try /Items with specific include parameters
                var itemsUri = new Uri(new Uri(baseUrl), "/Items?includeItemTypes=CollectionFolder&limit=100");
                Log($"Attempting endpoint 2: {itemsUri}");
                using var itemsResp = await http.GetAsync(itemsUri).ConfigureAwait(false);

                if (itemsResp.IsSuccessStatusCode)
                {
                    var content = await itemsResp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    try
                    {
                        var result = JsonSerializer.Deserialize<JellyfinItemsResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        
                        if (result?.Items != null && result.Items.Count > 0)
                        {
                            var libraries = result.Items
                                .Where(i => i.Name != null)
                                .Select(i => new JellyfinLibrary { Id = i.Id, Name = i.Name })
                                .ToList();

                            Log($"Found {libraries.Count} libraries via CollectionFolder endpoint");
                            return libraries;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"Failed to parse CollectionFolder response: {ex.Message}");
                    }
                }

                // Endpoint 3: Try /Items with Folder type
                var foldersUri = new Uri(new Uri(baseUrl), "/Items?includeItemTypes=Folder&filters=IsFolder&limit=100");
                Log($"Attempting endpoint 3: {foldersUri}");
                using var foldersResp = await http.GetAsync(foldersUri).ConfigureAwait(false);

                if (foldersResp.IsSuccessStatusCode)
                {
                    var content = await foldersResp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    try
                    {
                        var result = JsonSerializer.Deserialize<JellyfinItemsResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        
                        if (result?.Items != null && result.Items.Count > 0)
                        {
                            var libraries = result.Items
                                .Where(i => i.Name != null)
                                .Select(i => new JellyfinLibrary { Id = i.Id, Name = i.Name })
                                .ToList();

                            Log($"Found {libraries.Count} folders via Folder endpoint");
                            return libraries;
                        }
                    }
                    catch { }
                }

                Log("All library endpoints exhausted. No libraries found.");
                return null;
            }
            catch (Exception ex)
            {
                Log($"Error fetching Jellyfin libraries: {ex.Message}");
                return null;
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            if (_cts == null)
            {
                Log("Watcher is not running.");
                return;
            }

            StatusTextBlock.Text = "Stopping...";
            _cts.Cancel();
            StopButton.IsEnabled = false;
            StartButton.IsEnabled = true;
            Log("Stop requested.");
        }

        private void Log(string message)
        {
            var logMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
            
            _ = DispatcherQueue.TryEnqueue(() =>
            {
                LogListBox.Items.Insert(0, logMessage);
                if (LogListBox.Items.Count > 500)
                    LogListBox.Items.RemoveAt(LogListBox.Items.Count - 1);
            });

            if (_logToFile)
            {
                lock (_logFileLock)
                {
                    try
                    {
                        _logFileWriter?.WriteLine(logMessage);
                    }
                    catch { }
                }
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            Log("Refresh button clicked.");
            StatusTextBlock.Text = "Refreshing...";
            
            string baseUrl = JellyfinBaseUrlTextBox.Text.Trim();
            string apiKey = JellyfinApiKeyBox.Password;
            string userId = JellyfinUserIdTextBox.Text.Trim();
            string webhook = DiscordWebhookTextBox.Text.Trim();

            if (string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(webhook))
            {
                Log("Fill Jellyfin URL, API key and Discord webhook before refreshing.");
                StatusTextBlock.Text = "Invalid configuration";
                return;
            }

            try
            {
                using var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(8) };
                http.DefaultRequestHeaders.Add("X-Emby-Token", apiKey);

                // Check and notify about new library items
                var newItemUri = new Uri(new Uri(baseUrl), "/Items?sortBy=DateCreated&sortOrder=Descending&limit=5");
                using var newItemResp = await http.GetAsync(newItemUri).ConfigureAwait(false);

                if (newItemResp.IsSuccessStatusCode)
                {
                    var content = await newItemResp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    try
                    {
                        var result = JsonSerializer.Deserialize<JellyfinItemsResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        
                        if (result?.Items != null && result.Items.Count > 0)
                        {
                            Log($"Refresh check found {result.Items.Count} recent items");
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"Error processing new items: {ex.Message}");
                    }
                }

                // Check and notify about playback status
                var sessionUri = new Uri(new Uri(baseUrl), "/Sessions");
                using var sessionResp = await http.GetAsync(sessionUri).ConfigureAwait(false);

                if (sessionResp.IsSuccessStatusCode)
                {
                    var content = await sessionResp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    try
                    {
                        var sessions = JsonSerializer.Deserialize<List<JellyfinSession>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                        Log($"Refresh check found {sessions.Count} active sessions");
                    }
                    catch (Exception ex)
                    {
                        Log($"Error processing sessions: {ex.Message}");
                    }
                }

                Log("Refresh completed successfully");
            }
            catch (Exception ex)
            {
                Log($"Error during refresh: {ex.Message}");
            }
            finally
            {
                StatusTextBlock.Text = "Ready";
            }
        }

        public class JellyfinWatcher
        {
            private Dictionary<string, SessionState> _previousStates = new();
            private HashSet<string> _knownItemIds = new();
            private HashSet<string> _selectedLibraryIds = new();

            public JellyfinWatcher(string baseUrl, string apiKey, string userId, int intervalSeconds, DiscordNotifier discordNotifier, Action<string> log, List<string>? selectedLibraries = null)
            {
                BaseUrl = baseUrl;
                ApiKey = apiKey;
                UserId = userId;
                IntervalSeconds = intervalSeconds;
                DiscordNotifier = discordNotifier;
                Log = log;
                _selectedLibraryIds = selectedLibraries != null ? new HashSet<string>(selectedLibraries) : new HashSet<string>();
            }

            public string BaseUrl { get; }
            public string ApiKey { get; }
            public string UserId { get; }
            public int IntervalSeconds { get; }
            public DiscordNotifier DiscordNotifier { get; }
            public Action<string> Log { get; }
            public HashSet<string> SelectedLibraryIds => _selectedLibraryIds;

            public async Task StartAsync(CancellationToken token)
            {
                Log("Watcher starting...");

                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        try
                        {
                            Log("Attempting to connect to Jellyfin...");
                            
                            using var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };
                            http.DefaultRequestHeaders.Add("X-Emby-Token", ApiKey);

                            await CheckForNewItemsAsync(http, token).ConfigureAwait(false);
                            await CheckPlaybackSessionsAsync(http, token).ConfigureAwait(false);
                        }
                        catch (HttpRequestException ex)
                        {
                            Log($"HTTP request failed: {ex.Message}");
                            if (ex.InnerException != null)
                            {
                                Log($"Inner exception: {ex.InnerException.Message}");
                            }
                        }
                        catch (TaskCanceledException ex)
                        {
                            Log($"Request timeout: {ex.Message}");
                        }
                        catch (Exception ex)
                        {
                            Log($"Unexpected error in polling loop: {ex.GetType().Name}: {ex.Message}");
                        }

                        try
                        {
                            await Task.Delay(TimeSpan.FromSeconds(IntervalSeconds), token).ConfigureAwait(false);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }
                finally
                {
                    Log("Watcher stopped.");
                }
            }

            private async Task CheckForNewItemsAsync(HttpClient http, CancellationToken token)
            {
                try
                {
                    // If no libraries selected, don't check for items
                    if (_selectedLibraryIds.Count == 0)
                    {
                        Log("No libraries selected for monitoring.");
                        return;
                    }

                    // Query items from each selected library
                    foreach (var libraryId in _selectedLibraryIds)
                    {
                        var uri = new Uri(new Uri(BaseUrl), $"/Items?ParentId={libraryId}&sortBy=DateCreated&sortOrder=Descending&limit=100");
                        Log($"Requesting new items from library {libraryId}: {uri}");
                        
                        using var response = await http.GetAsync(uri, token).ConfigureAwait(false);

                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
                            
                            try
                            {
                                var result = JsonSerializer.Deserialize<JellyfinItemsResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                                
                                if (result?.Items != null)
                                {
                                    Log($"Found {result.Items.Count} items in library {libraryId}");

                                    foreach (var item in result.Items)
                                    {
                                        if (item.Id == null || item.Name == null)
                                            continue;

                                        // Skip folder/collection items
                                        if (item.Type == "CollectionFolder" || item.Type == "Folder")
                                        {
                                            continue;
                                        }

                                        if (!_knownItemIds.Contains(item.Id))
                                        {
                                            _knownItemIds.Add(item.Id);
                                            Log($"New item detected: {item.Name} (Type: {item.Type})");

                                            try
                                            {
                                                await DiscordNotifier.NotifyAsync(
                                                    "New Jellyfin Library Item",
                                                    $"Added: {item.Name}").ConfigureAwait(false);
                                                Log("Discord notification sent successfully");
                                            }
                                            catch (Exception ex)
                                            {
                                                Log($"Failed to send Discord notification: {ex.Message}");
                                            }
                                        }
                                    }
                                }
                            }
                            catch (JsonException ex)
                            {
                                Log($"Failed to parse items response for library {libraryId}: {ex.Message}");
                            }
                        }
                        else
                        {
                            Log($"Jellyfin API error when fetching items from library {libraryId}: HTTP {(int)response.StatusCode}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log($"Error checking for new items: {ex.Message}");
                }
            }

            private async Task CheckPlaybackSessionsAsync(HttpClient http, CancellationToken token)
            {
                try
                {
                    var uri = new Uri(new Uri(BaseUrl), "/Sessions");
                    Log($"Requesting sessions: {uri}");
                    
                    using var response = await http.GetAsync(uri, token).ConfigureAwait(false);

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);

                        try
                        {
                            var sessions = JsonSerializer.Deserialize<List<JellyfinSession>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                            Log($"Successfully deserialized {sessions.Count} sessions");
                            await ProcessSessionsAsync(sessions, token).ConfigureAwait(false);
                        }
                        catch (JsonException ex)
                        {
                            Log($"Failed to parse Jellyfin response: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log($"Error checking playback sessions: {ex.Message}");
                }
            }

            private async Task ProcessSessionsAsync(List<JellyfinSession> sessions, CancellationToken token)
            {
                Log($"Total sessions received: {sessions.Count}");
                
                var userSessions = string.IsNullOrEmpty(UserId)
                    ? sessions.Where(s => s.NowPlayingItem != null).ToList()
                    : sessions.Where(s => s.UserId == UserId && s.NowPlayingItem != null).ToList();

                Log($"Sessions for user {(string.IsNullOrEmpty(UserId) ? "ANY" : UserId)}: {userSessions.Count}");

                foreach (var session in userSessions)
                {
                    if (session.Id == null || session.NowPlayingItem?.Name == null)
                    {
                        Log("Skipping session: missing ID or ItemName");
                        continue;
                    }

                    var currentState = new SessionState
                    {
                        ItemName = session.NowPlayingItem.Name,
                        IsPlaying = session.PlayState?.IsPaused == false
                    };

                    if (!_previousStates.TryGetValue(session.Id, out var previousState))
                    {
                        _previousStates[session.Id] = currentState;
                        Log($"Started tracking: {currentState.ItemName}");
                    }
                    else if (previousState.ItemName != currentState.ItemName || previousState.IsPlaying != currentState.IsPlaying)
                    {
                        string action = currentState.IsPlaying ? "started" : "paused";
                        if (previousState.ItemName != currentState.ItemName)
                        {
                            action = "started playing";
                        }

                        Log($"Playback change detected: {action} - {currentState.ItemName}");

                        try
                        {
                            await DiscordNotifier.NotifyAsync(
                                "Jellyfin Playback",
                                $"{action} {currentState.ItemName}").ConfigureAwait(false);
                            Log("Discord notification sent successfully");
                        }
                        catch (Exception ex)
                        {
                            Log($"Failed to send Discord notification: {ex.Message}");
                        }

                        _previousStates[session.Id] = currentState;
                    }
                }

                var activeSessions = new HashSet<string>(userSessions.Where(s => s.Id != null).Select(s => s.Id!));
                var sessionsToRemove = _previousStates.Keys.Where(k => !activeSessions.Contains(k)).ToList();
                foreach (var sessionId in sessionsToRemove)
                {
                    _previousStates.Remove(sessionId);
                    Log($"Session ended: {sessionId}");
                }
            }
        }

        private class SessionState
        {
            public string ItemName { get; set; } = string.Empty;
            public bool IsPlaying { get; set; }
        }

        private class JellyfinSession
        {
            public string? Id { get; set; }
            public string? UserId { get; set; }
            public JellyfinItem? NowPlayingItem { get; set; }
            public PlayState? PlayState { get; set; }
        }

        private class PlayState
        {
            public bool IsPaused { get; set; }
        }

        private class JellyfinItemsResponse
        {
            public List<JellyfinItem>? Items { get; set; }
            public int TotalRecordCount { get; set; }
        }

        private class JellyfinLibrariesResponse
        {
            public List<JellyfinItem>? Items { get; set; }
        }

        private class JellyfinLibrary
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
        }

        private class JellyfinLibraryOption
        {
            public string Id { get; set; } = string.Empty;
            public string? DisplayName { get; set; }
        }

        private class JellyfinLibraryStructure
        {
            public List<JellyfinLibraryOption>? LibraryOptions { get; set; }
        }

        private class JellyfinItem
        {
            public string? Id { get; set; }
            public string? Name { get; set; }
            public string? ParentId { get; set; }
            public string? Type { get; set; }
            public DateTime? DateCreated { get; set; }
        }

        private void MainWindow_Closed(object sender, WindowEventArgs args)
        {
            // Close the application normally
            CloseLogFile();
        }

        private void InitializeTrayIcon()
        {
            // Placeholder - tray icons not supported in WinUI 3 yet
        }

        private void ShowWindow()
        {
            this.Activate();
        }

        private void CloseApplication()
        {
            CloseLogFile();
            Application.Current.Exit();
        }
    }
}
