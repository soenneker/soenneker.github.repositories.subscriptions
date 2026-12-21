using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;

namespace Soenneker.GitHub.Repositories.Subscriptions.Tests;

public sealed class RequestTests
{
    [Test]
    public async Task Subscription_uses_the_repository_endpoint(CancellationToken cancellationToken)
    {
        using var client = new LocalGitHubClient(request => request.RequestUri!.AbsolutePath == "/repos/owner/repo/subscription"
            ? """{"subscribed":true}"""
            : throw new InvalidOperationException("Unexpected subscription endpoint."));
        var util = new GitHubRepositoriesSubscriptionsUtil(NullLogger<GitHubRepositoriesSubscriptionsUtil>.Instance, client);
        var status = await util.GetStatus("owner", "repo", cancellationToken);
        var subscribed = await util.Subscribe("owner", "repo", cancellationToken);
        await util.Unsubscribe("owner", "repo", cancellationToken);
        if (status?.Subscribed != true || subscribed.Subscribed != true || client.Calls != 3)
            throw new InvalidOperationException("Unexpected subscription result.");
    }
}
