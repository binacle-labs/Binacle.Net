using System.Text.Json;

namespace Binacle.Net.Kernel.Serialization;

public sealed class JsonNullValueException : JsonException
{
	private readonly int? listIndex;

	public JsonNullValueException(int? listIndex = null)
	{
		this.listIndex = listIndex;
	}

	// Built on read: System.Text.Json fills Path in after the throw, and it stops at the list.
	public override string Message
	{
		get
		{
			var path = this.Path?.TrimStart('$', '.');
			var index = this.listIndex is null ? string.Empty : $"[{this.listIndex}]";

			return $"'{path}{index}' must not be null.";
		}
	}
}
