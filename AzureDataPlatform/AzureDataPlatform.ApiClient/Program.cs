using AzureDataPlatform.ApiClient;
using Polly;
using Polly.Extensions.Http;

var host = Host.CreateDefaultBuilder(args)
	.ConfigureServices((context, services) =>
	{
		services.AddLogging(config => config.AddConsole());

		services.AddHttpClient("ApiClient")
			.SetHandlerLifetime(TimeSpan.FromMinutes(5))
			.AddPolicyHandler(GetRetryPolicy());

		services.AddHostedService<ApiIngestionWorker>();
	})
	.Build();

await host.RunAsync();

static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
	return HttpPolicyExtensions
		.HandleTransientHttpError()
		.OrResult(msg => (int)msg.StatusCode == 429)
		.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
			onRetry: (outcome, timespan, retryAttempt, context) =>
			{
				Console.WriteLine($"Retry {retryAttempt} after {timespan.TotalSeconds}s due to {outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()}");
			});
}