using AzureDataPlatform.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var services = new ServiceCollection()
	.AddLogging(config => config.AddConsole())
	.BuildServiceProvider();

var logger = services.GetRequiredService<ILogger<CsvSalesRecordIngestor>>();

var filePath = args.Length > 0  ? args[0] : "data/sales.csv";

await using var stream = File.OpenRead(filePath);
var ingestor = new CsvSalesRecordIngestor(logger);

await foreach (var record in ingestor.ReadAsync(stream))
{
	Console.WriteLine($"{record.OrderId} | {record.OrderDate} | {record.Amount}");
}