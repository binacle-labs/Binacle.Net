using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Binacle.Net.Kernel.Serialization;

namespace Binacle.Net.Kernel.UnitTests.Serialization;

[Trait("Behavioral Tests", "Ensures a null is refused where a contract forbids it")]
public class JsonNotNullAttributeTests
{
	private class Item
	{
		[JsonNotNull]
		public string ID { get; set; } = "";
	}

	// The v4 contracts declare their properties on a base class.
	private abstract class RequestBase
	{
		[JsonNotNull]
		public List<Item> Items { get; set; } = [];

		public List<Item>? Unmarked { get; set; }
	}

	private class Request : RequestBase;

	private static readonly JsonSerializerOptions options = new(JsonSerializerDefaults.Web)
	{
		TypeInfoResolver = new DefaultJsonTypeInfoResolver().WithAddedModifier(JsonNotNullAttribute.Modifier)
	};

	[Theory]
	[InlineData("""{"items":null}""", "'items' must not be null.")]
	[InlineData("""{"items":[null]}""", "'items[0]' must not be null.")]
	[InlineData("""{"items":[{"id":"a"},null]}""", "'items[1]' must not be null.")]
	[InlineData("""{"items":[{"id":"a"},{"id":null}]}""", "'items[1].id' must not be null.")]
	public void A_Null_Is_Refused_And_The_Message_Names_The_Field(string json, string message)
	{
		var exception = Should.Throw<JsonNullValueException>(
			() => JsonSerializer.Deserialize<Request>(json, options)
		);

		exception.Message.ShouldBe(message);
	}

	[Fact]
	public void A_Value_Is_Read()
	{
		var request = JsonSerializer.Deserialize<Request>("""{"items":[{"id":"a"},{"id":"b"}]}""", options);

		request.ShouldNotBeNull();
		request.Items.Select(x => x.ID).ShouldBe(["a", "b"]);
	}

	[Theory]
	[InlineData("""{"unmarked":null}""")]
	[InlineData("""{"unmarked":[null]}""")]
	public void A_Property_Without_The_Attribute_Still_Takes_A_Null(string json)
	{
		Should.NotThrow(() => JsonSerializer.Deserialize<Request>(json, options));
	}
}
