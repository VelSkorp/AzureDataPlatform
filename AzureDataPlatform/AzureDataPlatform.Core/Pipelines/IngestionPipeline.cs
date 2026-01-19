using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Core
{
	public sealed class IngestionPipeline<T>(IDataSource source, IDataIngestor<T> ingestor, ILogger<IngestionPipeline<T>> logger)
	{
		public async IAsyncEnumerable<T> ExecuteAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
		{
			logger.LogInformation($"Starting ingestion from {source.SourceName}");

			await using var stream = await source.OpenAsync(cancellationToken);

			await foreach (var record in ingestor.ReadAsync(stream, cancellationToken))
			{
				yield return record;
			}

			logger.LogInformation($"Finished ingestion from {source.SourceName}");
		}
	}
}