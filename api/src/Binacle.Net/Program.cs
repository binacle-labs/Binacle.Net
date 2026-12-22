using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Binacle.Net;
using Binacle.Net.DiagnosticsModule;
using Binacle.Net.ExtensionMethods;
using Binacle.Net.Kernel.Cors;
using Binacle.Net.Kernel.Features;
using Binacle.Net.Kernel.Instance;
using Binacle.Net.Kernel.OpenApi.ExtensionsMethods;
using Binacle.Net.Kernel.Serialization;
using Binacle.Net.ServiceModule;
using Binacle.Net.Services;
using Binacle.Net.UIModule;
using FluentValidation;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.Json;
using OpenApiExamples.ExtensionMethods;
using Serilog;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Binacle.Net;

public static class Program
{
	public static async Task Main(string[] args)
	{
		var builder = WebApplication.CreateSlimBuilder(args);
		builder.BootstrapLogger();

		// Ommited by Slim builder
		builder.WebHost.UseKestrelHttpsConfiguration();

		// Ommited by Slim builder
		builder.WebHost.UseQuic(); //HTTP 3 support

		var configFilesPath = $"{Directory.GetCurrentDirectory()}/Config_Files";
		var appSettingsFile = "appsettings.json";
		var appSettingsEnvironmentFile = $"appsettings.{builder.Environment.EnvironmentName}.json";

		// Built before any module file loads, so a module that is off loads none of its files.
		var featureConfiguration = new ConfigurationBuilder()
			.SetBasePath(configFilesPath)
			.AddJsonFile(appSettingsFile, optional: true)
			.AddJsonFile(appSettingsEnvironmentFile, optional: true)
			.AddEnvironmentVariables()
			.AddCommandLine(args)
			.Build();

		Feature.Manager = new FeatureManagerConfiguration()
			.ReadFrom.Configuration(featureConfiguration)
			.ReadFrom.EnvironmentVariables()
			.CreateManager();

		builder.Configuration
			.SetBasePath(configFilesPath);

		// Every JSON file first. The last source with a key wins.
		builder.AddJsonConfiguration(
			filePath: appSettingsFile,
			environmentFilePath: appSettingsEnvironmentFile,
			optional: true,
			reloadOnChange: true
		);
		builder.AddJsonConfigurationFile<BinPresetOptions>();
		builder.AddCorsFile("Cors.json");
		builder.AddJsonConfigurationFile<ForwardedHeadersConfigurationOptions>();
		builder.AddDiagnosticsModuleConfiguration();

		if (Feature.IsEnabled("SERVICE_MODULE"))
		{
			builder.AddServiceModuleConfiguration();
		}

		builder.Configuration.AddEnvironmentVariables();
		builder.Configuration.AddCommandLine(args);

		Log.Information("{ModuleName} module. Status {Status}", "Core", "Initializing");

		builder.AddValidatableConfigurationOptions<BinPresetOptions>();
		builder.AddValidatableConfigurationOptions<ForwardedHeadersConfigurationOptions>();

		builder.Services.AddValidatorsFromAssemblyContaining<IApiMarker>(
			ServiceLifetime.Singleton,
			includeInternalTypes: true
		);
		builder.Services.AddEndpointsApiExplorer();


		builder.Services.ConfigureHttpJsonOptions(options =>
		{
			options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
			options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
			options.SerializerOptions.TypeInfoResolver = options.SerializerOptions.TypeInfoResolver!
				.WithAddedModifier(JsonNotNullAttribute.Modifier);
		});
		builder.Services.Configure<JsonOptions>(options =>
		{
			options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
		});

		builder.Services.AddTransient(typeof(IOptionalDependency<>), typeof(OptionalDependency<>));

		builder.Services.AddSingleton(_ => TimeProvider.System);
		builder.Services.AddBinacleServices();

		builder.Services.AddOpenApiDocumentsFromAssemblyContaining<IApiMarker>();

		builder.Services.AddOpenApiExamples(options =>
		{
			options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
			options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
		});

		builder.Services.Configure<RouteOptions>(options =>
		{
			options.LowercaseQueryStrings = true;
			options.LowercaseUrls = true;
		});


		builder.Services.AddExceptionHandler<InternalServerErrorExceptionHandler>();
		builder.Services.AddProblemDetails(options =>
		{
			options.CustomizeProblemDetails = context =>
			{
				context.ProblemDetails.Instance =
					$"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
				context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);
				var activity = context.HttpContext.Features.Get<IHttpActivityFeature>()?.Activity;
				context.ProblemDetails.Extensions.TryAdd("traceId", activity?.Id);
			};
		});

		builder.Services.AddCorsPolicy(CorsPolicy.CoreApi);

		builder.ConfigureForwardedHeaders();

		Log.Information("{ModuleName} module. Status {Status}", "Core", "Initialized");

		builder.AddDiagnosticsModule();

		if (Feature.IsEnabled("SERVICE_MODULE"))
		{
			builder.AddServiceModule();
		}

		if (Feature.IsEnabled("UI_MODULE"))
		{
			builder.AddUIModule();
		}

		// SWAGGER_UI from environment vars
		var swaggerEnabled = Feature.IsEnabled("SWAGGER_UI");

		// SCALAR_UI from environment vars
		var scalarEnabled = Feature.IsEnabled("SCALAR_UI");

		// Filled once at startup, not read live. BinPresetOptions.ReloadOnChange is true, so an operator who
		// edits Presets.json will see this page disagree with /api/v4/presets until the process restarts.
		var binPresetOptions = builder.Configuration.GetConfigurationOptions<BinPresetOptions>();
		var instancePresets = binPresetOptions.ToInstancePresets();

		builder.Services.Configure<InstanceOptions>(options =>
		{
			if (swaggerEnabled)
			{
				options.AddFeature("SwaggerUI", "/swagger");
			}

			if (scalarEnabled)
			{
				options.AddFeature("ScalarUI", "/scalar");
			}

			options.SetPresets(instancePresets);
		});

		// Reserved whether or not the UI that serves them is switched on, so a mistyped API route never comes
		// back as a web page.
		builder.Services.Configure<ReservedPathOptions>(options =>
		{
			options.AddPrefix("/api");
			options.AddPrefix("/openapi");
			options.AddPrefix("/swagger");
			options.AddPrefix("/scalar");
		});

		var app = builder.Build();

		// Rewrites Connection.RemoteIpAddress and Request.Scheme to the caller's, so it must run before anything
		// reads either. Options come from DI; the overload taking an instance would bypass them.
		app.UseForwardedHeaders();

		// Omited by Slim builder
		app.UseHttpsRedirection();

		app.UseExceptionHandler();

		app.UseCors();

		app.MapApiDocumentUi(swaggerEnabled, scalarEnabled);

		app.UseDiagnosticsModule();

		if (Feature.IsEnabled("SERVICE_MODULE"))
		{
			app.UseServiceModule();
		}

		if (Feature.IsEnabled("UI_MODULE"))
		{
			app.UseUIModule();
		}

		app.RegisterEndpointsFromAssemblyContaining<IApiMarker>();

		await app.RunStartupTasksAsync();
		await app.RunAsync();
	}
}
