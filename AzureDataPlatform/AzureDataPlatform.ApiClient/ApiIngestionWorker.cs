using AzureDataPlatform.Core;

namespace AzureDataPlatform.ApiClient
{
	public class ApiIngestionWorker(ILogger<ApiIngestionWorker> logger, IngestionPipeline<SalesRecord> pipeline) : BackgroundService
	{
		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			logger.LogInformation("API ingestion worker started.");

			await foreach (var record in pipeline.ExecuteAsync(stoppingToken))
			{
				logger.LogInformation($"{record.OrderId} | {record.OrderDate} | {record.Amount}");
			}

			logger.LogInformation("API ingestion worker finished.");
		}
	}
}