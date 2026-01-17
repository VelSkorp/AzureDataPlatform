using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Core
{
	public sealed class IngestionPipeline<T>
	{
		private readonly IDataSource _source;
		private readonly IDataIngestor<T> _ingestor;
		private readonly ILogger<IngestionPipeline<T>> _logger;

		public IngestionPipeline(IDataSource source, IDataIngestor<T> ingestor, ILogger<IngestionPipeline<T>> logger)
		{
			_source = source;
			_ingestor = ingestor;
			_logger = logger;
		}

		public async IAsyncEnumerable<T> ExecuteAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
		{
			_logger.LogInformation($"Starting ingestion from {_source.SourceName}");

			await using var stream = await _source.OpenAsync(cancellationToken);

			await foreach (var record in _ingestor.ReadAsync(stream, cancellationToken))
			{
				yield return record;
			}

			_logger.LogInformation($"Finished ingestion from {_source.SourceName}");
		}
	}
}