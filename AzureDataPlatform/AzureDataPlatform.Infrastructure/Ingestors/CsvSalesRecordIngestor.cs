using System.Globalization;
using System.Runtime.CompilerServices;
using AzureDataPlatform.Core;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Infrastructure
{
	public sealed class CsvSalesRecordIngestor(ILogger<CsvSalesRecordIngestor> logger) : BaseSalesRecordIngestor(logger), IDataIngestor<SalesRecord>
	{
		public async IAsyncEnumerable<SalesRecord> ReadAsync(Stream source, [EnumeratorCancellation] CancellationToken cancellationToken = default)
		{
			using var reader = new StreamReader(source);
			using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
			{
				HasHeaderRecord = true,
				IgnoreBlankLines = true,
				DetectDelimiter = true,
				TrimOptions = TrimOptions.Trim,
				HeaderValidated = null,
				MissingFieldFound = null,
				ReadingExceptionOccurred = args =>
				{
					_logger.LogWarning($"Bad CSV data found on row {args.Exception.Context?.Parser?.Row}");
					return false;
				}
			});

			await foreach (var record in YieldValidRecordsAsync(csv.GetRecordsAsync<SalesRecord>(cancellationToken), cancellationToken))
			{
				yield return record;
			}
		}
	}
}