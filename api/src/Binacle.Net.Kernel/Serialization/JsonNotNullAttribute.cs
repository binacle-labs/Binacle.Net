using System.Collections;
using System.Text.Json.Serialization.Metadata;

namespace Binacle.Net.Kernel.Serialization;

// Refuses a JSON null for the property, and a null inside it when it is a list. The reader lets both through,
// whatever the C# type says.
[AttributeUsage(AttributeTargets.Property)]
public sealed class JsonNotNullAttribute : Attribute
{
	// Does nothing until it is added to the serializer's TypeInfoResolver.
	public static void Modifier(JsonTypeInfo typeInfo)
	{
		foreach (var property in typeInfo.Properties)
		{
			var isMarked = property.AttributeProvider?.IsDefined(typeof(JsonNotNullAttribute), inherit: true) ?? false;
			if (isMarked && property.Set is { } set)
			{
				property.Set = (target, value) =>
				{
					ThrowOnNull(value);
					set(target, value);
				};
			}
		}
	}

	private static void ThrowOnNull(object? value)
	{
		if (value is null)
		{
			throw new JsonNullValueException();
		}

		if (value is not IList list)
		{
			return;
		}

		for (var i = 0; i < list.Count; i++)
		{
			if (list[i] is null)
			{
				throw new JsonNullValueException(i);
			}
		}
	}
}
