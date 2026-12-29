using System.Net;
using System.Net.Http.Headers;
using Binacle.Net.ServiceModule.Domain.Accounts.Entities;
using Binacle.Net.ServiceModule.Domain.Accounts.Models;
using Binacle.Net.ServiceModule.Domain.Subscriptions.Entities;
using Binacle.Net.ServiceModule.Domain.Subscriptions.Models;
using Binacle.Net.ServiceModule.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Binacle.Net.ServiceModule.IntegrationTests.RateLimiting;

// Who gets which limit is covered by the unit tests. What is here is the wiring - that the token on a real
// request reaches the policy.
[Trait("Rate Limiting Tests", "Ensures the ApiUsage limit reads the caller's token")]
[Collection(nameof(RateLimiterCollection))]
public class ApiUsageWithToken
{
	private const string routePath = "/api/v4/pack/bin";

	[Fact(DisplayName = $"POST {routePath}. A demo subscription has its own limit")]
	public async Task Post_WithADemoSubscription_HasItsOwnLimit()
	{
		await using var api = new RateLimitedBinacleApi();
		var client = api.CreateClient();
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", DemoToken(api));

		for (var request = 1; request <= RateLimitedBinacleApi.DemoSubscriptionPermitLimit; request++)
		{
			var allowed = await Post(client);

			allowed.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
		}

		var limited = await Post(client);
		limited.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);

		client.DefaultRequestHeaders.Authorization = null;
		var anonymous = await Post(client);
		anonymous.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
	}

	// Packing needs no login, so a bad token must not lock the caller out.
	[Fact(DisplayName = $"POST {routePath}. A bad token is not a 401")]
	public async Task Post_WithABadToken_IsNot_401Unauthorized()
	{
		await using var api = new RateLimitedBinacleApi();
		var client = api.CreateClient();
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not-a-token");

		var response = await Post(client);

		response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
	}

	// The body is rejected, so a request that gets past the limiter answers 400.
	private static Task<HttpResponseMessage> Post(HttpClient client)
		=> client.PostAsync(routePath, ApiUsageEndpoints.RejectedBody(), TestContext.Current.CancellationToken);

	// The limiter reads only the token, so nothing is stored.
	private static string DemoToken(RateLimitedBinacleApi api)
	{
		var account = new Account(
			"demo@test.binacle.net",
			AccountRole.User,
			"demo@test.binacle.net",
			AccountStatus.Active,
			DateTimeOffset.UtcNow,
			Guid.NewGuid()
		);
		var subscription = new Subscription(
			account.Id,
			SubscriptionStatus.Active,
			SubscriptionType.Demo,
			DateTimeOffset.UtcNow
		);

		return api.Services.GetRequiredService<ITokenService>().GenerateToken(account, subscription).TokenValue;
	}
}
