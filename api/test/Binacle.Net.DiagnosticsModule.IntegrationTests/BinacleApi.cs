using System.Diagnostics;
using Binacle.Net;
using Binacle.Net.DiagnosticsModule.IntegrationTests;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

[assembly: AssemblyFixture(typeof(BinacleApi))]

namespace Binacle.Net.DiagnosticsModule.IntegrationTests;

public sealed class BinacleApi : WebApplicationFactory<IApiMarker>
{
	public const string HealthCheckPath = "/_health";

	// Outside the content root, where a local run of the app keeps its own packing logs.
	private static readonly string PackingLogsPath =
		Path.Combine(Path.GetTempPath(), $"binacle-packing-logs-{Guid.NewGuid():N}");

	private static readonly Dictionary<string, string?> ConfigurationValues = new()
	{
		// OpenTelemetry is set up only when an exporter is on. All three signals off: nothing leaves the process.
		{ "OpenTelemetry:Otlp:Enabled", bool.TrueString },
		{ "OpenTelemetry:Otlp:Metrics", bool.FalseString },
		{ "OpenTelemetry:Otlp:Tracing", bool.FalseString },
		{ "OpenTelemetry:Otlp:Logging", bool.FalseString },
		{ "PackingLogs:Enabled", bool.TrueString },
		{ "PackingLogs:Path", PackingLogsPath },
		{ "HealthChecks:Enabled", bool.TrueString },
		{ "HealthChecks:Path", HealthCheckPath },
		// The packing call logs at Debug.
		{ "Serilog:MinimumLevel:Override:Binacle.Net", "Debug" },
	};

	public BinacleApi()
	{
		this.Client = this.CreateClient();
	}

	public HttpClient Client { get; }

	public ExportedItems<Activity> Spans { get; } = new();
	public ExportedItems<MetricSnapshot> Metrics { get; } = new();
	public ExportedItems<LogRecord> Logs { get; } = new();
	public PackingLogFiles PackingLogs { get; } = new(PackingLogsPath);

	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		var configuration = new ConfigurationBuilder()
			.AddInMemoryCollection(ConfigurationValues)
			.Build();

		builder
			.UseEnvironment("Test")
			// Reaches Program.cs as args, so it beats every config file while the modules register.
			.UseConfiguration(configuration);

		builder.ConfigureTestServices(services =>
		{
			services.ConfigureOpenTelemetryTracerProvider(tracing => tracing.AddInMemoryExporter(this.Spans));
			services.ConfigureOpenTelemetryMeterProvider(metrics => metrics.AddInMemoryExporter(this.Metrics));
			services.ConfigureOpenTelemetryLoggerProvider(logging => logging.AddInMemoryExporter(this.Logs));
		});
	}

	public override async ValueTask DisposeAsync()
	{
		// First, because stopping the host still writes what is queued.
		await base.DisposeAsync();

		if (Directory.Exists(PackingLogsPath))
		{
			Directory.Delete(PackingLogsPath, recursive: true);
		}
	}

	public void FlushMetrics()
	{
		this.Services.GetRequiredService<MeterProvider>().ForceFlush();
	}
}
