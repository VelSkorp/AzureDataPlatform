using AzureDataPlatform.Core;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Functions
{
	public class IngestSalesFunction(ILogger<IngestSalesFunction> logger, IngestionPipeline<SalesRecord> pipeline)
	{
		[Function("IngestSales")]
		public async Task RunAsync([TimerTrigger("0 0 * * * *")] TimerInfo timer)
		{
			if (timer.IsPastDue)
			{
				logger.LogWarning("Timer trigger is running late!");
			}

			if (timer.ScheduleStatus is not null)
			{
				logger.LogInformation($"Last run: {timer.ScheduleStatus.Last}, Next run: {timer.ScheduleStatus.Next}");
			}

			logger.LogInformation($"Ingestion started at {DateTime.UtcNow}");

			try
			{
				await foreach (var record in pipeline.ExecuteAsync())
				{
					logger.LogInformation($"{record.OrderId} | {record.OrderDate} | {record.Amount}");
				}
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Error during ingestion");
			}

			logger.LogInformation($"Function finished at {DateTime.UtcNow}");
		}
	}
}
