using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Core
{
	public sealed class JsonSalesRecordIngestor : IDataIngestor<SalesRecord>
	{
		private readonly ILogger<JsonSalesRecordIngestor> _logger;

		public JsonSalesRecordIngestor(ILogger<JsonSalesRecordIngestor> logger)
		{
			_logger = logger;
		}

		public async IAsyncEnumerable<SalesRecord> ReadAsync(Stream source, [EnumeratorCancellation] CancellationToken cancellationToken = default)
		{
			var records = await JsonSerializer.DeserializeAsync<List<SalesRecord>>(source, cancellationToken: cancellationToken);

			if (records is null)
			{
				yield break;
			}

			foreach (var record in records)
			{
				if (RecordValidation.IsValid(record, _logger))
				{
					yield return record;
				}
			}
		}
	}
}