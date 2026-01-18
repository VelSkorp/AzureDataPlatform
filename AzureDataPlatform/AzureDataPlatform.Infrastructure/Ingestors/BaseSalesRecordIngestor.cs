using System.Runtime.CompilerServices;
using AzureDataPlatform.Core;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Infrastructure
{
	public class BaseSalesRecordIngestor
	{
		protected readonly ILogger _logger;

		protected BaseSalesRecordIngestor(ILogger logger)
		{
			_logger = logger;
		}

		protected async IAsyncEnumerable<SalesRecord> YieldValidRecordsAsync(IAsyncEnumerable<SalesRecord>? records, [EnumeratorCancellation] CancellationToken cancellationToken = default)
		{
			if (records is null)
			{
				yield break;
			}

			await foreach (var record in records.WithCancellation(cancellationToken))
			{
				var result = RecordValidator.Validate(record);

				if (result.IsValid)
				{
					yield return record;
				}
				else
				{
					foreach (var error in result.Errors)
					{
						_logger.LogWarning($"Validation error {error} for OrderId {record.OrderId}");
					}
				}
			}
		}
	}
}