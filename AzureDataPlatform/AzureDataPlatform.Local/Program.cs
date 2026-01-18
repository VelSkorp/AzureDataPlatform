using AzureDataPlatform.Core;
using AzureDataPlatform.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var services = new ServiceCollection()
	.AddLogging(config => config.AddConsole())
	.BuildServiceProvider();

var ingestorLogger = services.GetRequiredService<ILogger<CsvSalesRecordIngestor>>();
var pipelineLogger = services.GetRequiredService<ILogger<IngestionPipeline<SalesRecord>>>();

var filePath = args.Length > 0  ? args[0] : "data/sales.csv";

var source = new FileDataSource(filePath);
var ingestor = new CsvSalesRecordIngestor(ingestorLogger);
var pipeline = new IngestionPipeline<SalesRecord>(source, ingestor, pipelineLogger);

await foreach (var record in pipeline.ExecuteAsync())
{
	Console.WriteLine($"{record.OrderId} | {record.OrderDate} | {record.Amount}");
}