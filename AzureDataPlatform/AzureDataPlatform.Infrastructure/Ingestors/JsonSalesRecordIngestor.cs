using System.Runtime.CompilerServices;
using System.Text.Json;
using AzureDataPlatform.Core;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Infrastructure
{
	public sealed class JsonSalesRecordIngestor(ILogger<JsonSalesRecordIngestor> logger) : BaseSalesRecordIngestor(logger), IDataIngestor<SalesRecord>
	{
		public async IAsyncEnumerable<SalesRecord> ReadAsync(Stream source, [EnumeratorCancellation] CancellationToken cancellationToken = default)
		{
			var records = await JsonSerializer.DeserializeAsync<IAsyncEnumerable<SalesRecord>>(source, cancellationToken: cancellationToken);

			await foreach (var record in YieldValidRecordsAsync(records, cancellationToken))
			{
				yield return record;
			}
		}
	}
}