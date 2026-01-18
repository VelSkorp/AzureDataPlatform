using AzureDataPlatform.ApiClient;

var host = Host.CreateDefaultBuilder(args)
	.ConfigureServices((context, services) =>
	{
		services.AddHttpClient();
		services.AddLogging(config => config.AddConsole());

		services.AddHostedService<ApiIngestionWorker>();
	})
	.Build();

await host.RunAsync();