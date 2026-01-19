using AzureDataPlatform.ApiClient;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = new HostBuilder()
	.ConfigureFunctionsWorkerDefaults()
	.ConfigureServices(services =>
	{
		services.AddApplicationInsightsTelemetryWorkerService();
		services.ConfigureFunctionsApplicationInsights();

		services.AddLogging(config => config.AddConsole());

		services.AddHttpClient("ApiClient")
			.SetHandlerLifetime(TimeSpan.FromMinutes(5))
			.AddPolicyHandler(ApiClientHelper.GetRetryPolicy());
	})
	.Build();

await host.RunAsync();