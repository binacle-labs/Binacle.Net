using System.Reflection;
using Binacle.Net.Kernel.Serialization;

namespace Binacle.Net.UnitTests;

// A list in a request without JsonNotNull lets a null through to the validators, which read it and answer 500.
[Trait("Behavioral Tests", "Ensures every list in a request refuses a null")]
public class RequestNotNullTests
{
	public static TheoryData<Type, string> RequestLists()
	{
		var data = new TheoryData<Type, string>();

		// Interfaces are skipped: the attribute belongs on the class that carries the property.
		var properties = typeof(IApiMarker).Assembly
			.GetTypes()
			.Where(x => x.IsClass && IsRequest(x))
			.SelectMany(x => x.GetProperties(
				BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly
			))
			.Where(x => x.PropertyType.IsGenericType
			            && x.PropertyType.GetGenericTypeDefinition() == typeof(List<>));

		foreach (var property in properties)
		{
			data.Add(property.DeclaringType!, property.Name);
		}

		return data;
	}

	private static bool IsRequest(Type type)
		=> typeof(v3.Contracts.IWithItems).IsAssignableFrom(type)
		   || typeof(v4.Contracts.IWithItems).IsAssignableFrom(type);

	[Theory]
	[MemberData(nameof(RequestLists))]
	public void A_Request_List_Carries_The_Attribute(Type declaringType, string propertyName)
	{
		declaringType.GetProperty(propertyName)!
			.GetCustomAttribute<JsonNotNullAttribute>()
			.ShouldNotBeNull();
	}

	// The set is discovered, so an empty one would pass.
	[Fact]
	public void The_Contracts_Declare_At_Least_One()
	{
		RequestLists().ShouldNotBeEmpty();
	}
}
