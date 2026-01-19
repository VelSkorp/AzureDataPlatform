using AzureDataPlatform.ApiClient;
using AzureDataPlatform.Infrastructure;

var host = Host.CreateDefaultBuilder(args)
	.ConfigureServices(services =>
	{
		services.AddLogging(config => config.AddConsole());

		services.AddHttpClient("ApiClient")
			.SetHandlerLifetime(TimeSpan.FromMinutes(5))
			.AddPolicyHandler(ApiClientHelper.GetRetryPolicy());

		services.AddSalesIngestion("https://api.example.com/sales");

		services.AddHostedService<ApiIngestionWorker>();
	})
	.Build();

await host.RunAsync();