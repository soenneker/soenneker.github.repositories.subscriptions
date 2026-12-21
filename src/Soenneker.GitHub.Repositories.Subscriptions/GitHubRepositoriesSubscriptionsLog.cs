using Microsoft.Extensions.Logging;
using System;

namespace Soenneker.GitHub.Repositories.Subscriptions;

internal static class GitHubRepositoriesSubscriptionsLog
{
    internal static readonly Action<ILogger, string?, string?, Exception?> Get =
        LoggerMessage.Define<string?, string?>(LogLevel.Debug, default, "Getting subscription status for repository {Owner}/{Repo}");

    internal static readonly Action<ILogger, string?, string?, Exception?> Subscribe =
        LoggerMessage.Define<string?, string?>(LogLevel.Debug, default, "Subscribing to repository {Owner}/{Repo}");

    internal static readonly Action<ILogger, string?, string?, Exception?> Unsubscribe =
        LoggerMessage.Define<string?, string?>(LogLevel.Debug, default, "Unsubscribing from repository {Owner}/{Repo}");
}
