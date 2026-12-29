using System.Security.Claims;
using System.Threading.RateLimiting;
using Binacle.Net.ServiceModule.Configuration;
using Binacle.Net.ServiceModule.Domain.Subscriptions.Models;
using Binacle.Net.ServiceModule.Models;
using Binacle.Net.ServiceModule.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Binacle.Net.ServiceModule.UnitTests;

[Trait("Behavioral Tests", "Ensures each kind of caller gets its own ApiUsage limit")]
public class ApiUsageRateLimitingPolicyTests
{
	private const int AnonymousPermitLimit = 3;
	private const int DemoPermitLimit = 5;

	private readonly ApiUsageRateLimitingPolicy policy;

	public ApiUsageRateLimitingPolicyTests()
	{
		var options = Options.Create(new RateLimiterConfigurationOptions
		{
			ApiUsageAnonymousConfiguration = RateLimiterConfiguration.Parse($"FixedWindow::{AnonymousPermitLimit}/60"),
			ApiUsageDemoSubscriptionConfiguration = RateLimiterConfiguration.Parse($"FixedWindow::{DemoPermitLimit}/60")
		});

		this.policy = new ApiUsageRateLimitingPolicy(options, NullLogger<ApiUsageRateLimitingPolicy>.Instance);
	}

	private static HttpContext AnonymousContext() => new DefaultHttpContext();

	private static HttpContext LoggedInContext(params Claim[] claims)
		=> new DefaultHttpContext
		{
			// Without an authentication type the identity does not count as logged in.
			User = new ClaimsPrincipal(new ClaimsIdentity(claims, authenticationType: "Test"))
		};

	private static HttpContext SubscriptionContext(string id, SubscriptionType type)
		=> LoggedInContext(
			new Claim(ApplicationClaimTypes.Subscription, id),
			new Claim(ApplicationClaimTypes.SubscriptionType, type.ToString())
		);

	private static void ShouldAllowOnly(RateLimitPartition<string> partition, int permits)
	{
		using var limiter = partition.Factory(partition.PartitionKey);

		for (var request = 1; request <= permits; request++)
		{
			limiter.AttemptAcquire().IsAcquired.ShouldBeTrue($"request {request}");
		}

		limiter.AttemptAcquire().IsAcquired.ShouldBeFalse();
	}

	[Fact]
	public void Anonymous_Callers_Share_One_Partition()
	{
		var first = this.policy.GetPartition(AnonymousContext());
		var second = this.policy.GetPartition(AnonymousContext());

		first.PartitionKey.ShouldBe(second.PartitionKey);
		ShouldAllowOnly(first, AnonymousPermitLimit);
	}

	[Fact]
	public void A_User_Without_A_Subscription_Counts_As_Anonymous()
	{
		var anonymous = this.policy.GetPartition(AnonymousContext());
		var user = this.policy.GetPartition(LoggedInContext());

		user.PartitionKey.ShouldBe(anonymous.PartitionKey);
		ShouldAllowOnly(user, AnonymousPermitLimit);
	}

	[Fact]
	public void Two_Demo_Subscriptions_Get_Two_Partitions()
	{
		var first = this.policy.GetPartition(SubscriptionContext("demo-1", SubscriptionType.Demo));
		var second = this.policy.GetPartition(SubscriptionContext("demo-2", SubscriptionType.Demo));

		first.PartitionKey.ShouldNotBe(second.PartitionKey);
		ShouldAllowOnly(first, DemoPermitLimit);
		ShouldAllowOnly(second, DemoPermitLimit);
	}

	[Fact]
	public void A_Normal_Subscription_Has_No_Limit()
	{
		var partition = this.policy.GetPartition(SubscriptionContext("normal-1", SubscriptionType.Normal));
		using var limiter = partition.Factory(partition.PartitionKey);

		// One past the highest limit above.
		for (var request = 1; request <= DemoPermitLimit + 1; request++)
		{
			limiter.AttemptAcquire().IsAcquired.ShouldBeTrue($"request {request}");
		}
	}
}
