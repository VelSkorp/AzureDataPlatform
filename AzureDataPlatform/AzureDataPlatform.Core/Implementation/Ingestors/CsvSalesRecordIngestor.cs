using System.Globalization;
using System.Runtime.CompilerServices;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Core
{
	public sealed class CsvSalesRecordIngestor : IDataIngestor<SalesRecord>
	{
		private readonly ILogger<CsvSalesRecordIngestor> _logger;

		public CsvSalesRecordIngestor(ILogger<CsvSalesRecordIngestor> logger)
		{
			_logger = logger;
		}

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

			await foreach (var record in csv.GetRecordsAsync<SalesRecord>(cancellationToken))
			{
				if (RecordValidation.IsValid(record, _logger))
				{
					yield return record;
				}
			}
		}
	}
}