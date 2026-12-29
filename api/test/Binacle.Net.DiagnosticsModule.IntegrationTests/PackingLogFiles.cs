using System.Text.Json;
using Binacle.Net.DiagnosticsModule.Logs.Models;

namespace Binacle.Net.DiagnosticsModule.IntegrationTests;

public sealed class PackingLogFiles
{
	private readonly string path;

	public PackingLogFiles(string path)
	{
		this.path = path;
	}

	public PackingLogEntry[] Snapshot()
	{
		// The app creates the folder in the background.
		if (!Directory.Exists(this.path))
		{
			return [];
		}

		return Directory.EnumerateFiles(this.path)
			.SelectMany(ReadLines)
			.Select(line => JsonSerializer.Deserialize<PackingLogEntry>(line)!)
			.ToArray();
	}

	private static string[] ReadLines(string file)
	{
		// ReadWrite, or reading would block the app's next write.
		using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using var reader = new StreamReader(stream);

		// Text after the last line break is an entry still being written.
		return reader.ReadToEnd().Split('\n')[..^1];
	}
}
