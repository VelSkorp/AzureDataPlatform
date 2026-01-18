using AzureDataPlatform.Core;
using AzureDataPlatform.Infrastructure;

namespace AzureDataPlatform.ApiClient
{
	public class ApiIngestionWorker(ILogger<ApiIngestionWorker> logger, IHttpClientFactory httpClientFactory) : BackgroundService
	{
		private readonly ILogger<ApiIngestionWorker> _logger = logger;
		private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			_logger.LogInformation("API ingestion worker started.");

			var httpClient = _httpClientFactory.CreateClient("ApiClient");
			var source = new HttpDataSource(httpClient, "https://api.example.com/sales");

			var ingestorLogger = LoggerFactory.Create(builder => builder.AddConsole())
											  .CreateLogger<JsonSalesRecordIngestor>();
			var pipelineLogger = LoggerFactory.Create(builder => builder.AddConsole())
											  .CreateLogger<IngestionPipeline<SalesRecord>>();

			var ingestor = new JsonSalesRecordIngestor(ingestorLogger);
			var pipeline = new IngestionPipeline<SalesRecord>(source, ingestor, pipelineLogger);

			await foreach (var record in pipeline.ExecuteAsync(stoppingToken))
			{
				_logger.LogInformation("{OrderId} | {Date} | {Amount}", record.OrderId, record.OrderDate, record.Amount);
			}

			_logger.LogInformation("API ingestion worker finished.");
		}
	}
}