using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JellyfinDiscordNotifier.Services
{
    public sealed class DiscordNotifier : IDisposable
    {
        private readonly HttpClient _http = new();

        public DiscordNotifier(string webhookUrl)
        {
            WebhookUrl = webhookUrl ?? throw new ArgumentNullException(nameof(webhookUrl));
        }

        public string WebhookUrl { get; }

        public async Task NotifyAsync(string title, string message, string? url = null)
        {
            var payload = new
            {
                username = "JellyfinNotifier",
                content = string.IsNullOrEmpty(url)
                    ? $"{title}\n{message}"
                    : $"{title}\n{message}\n{url}"
            };

            var json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var res = await _http.PostAsync(WebhookUrl, content).ConfigureAwait(false);

            res.EnsureSuccessStatusCode();
        }

        public void Dispose() => _http.Dispose();
    }
}