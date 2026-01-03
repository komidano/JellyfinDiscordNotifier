using System;

namespace JellyfinDiscordNotifier.Services
{
    public sealed record JellyfinItem
    {
        public string Id { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public DateTime? DateCreated { get; init; }
    }
}