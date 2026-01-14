using System.Runtime.CompilerServices;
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

			await reader.ReadLineAsync(cancellationToken);

			while (true)
			{
				var line = await reader.ReadLineAsync(cancellationToken);

				if (line is null)
				{
					break;
				}

				if (string.IsNullOrWhiteSpace(line))
				{
					continue;
				}

				var columns = line.Split(',');

				if (ValidateColumns(columns))
				{
					continue;
				}

				yield return new SalesRecord
				{
					OrderId = columns[0],
					OrderDate = DateTime.Parse(columns[1]),
					CustomerId = columns[2],
					ProductId = columns[3],
					Amount = decimal.Parse(columns[4]),
					Currency = columns[5]
				};
			}
		}

		public bool ValidateColumns(string[] columns)
		{
			if (columns.Length != 6)
			{
				_logger.LogWarning($"Skipping invalid CSV line: {columns}");
				return true;
			}

			if (!DateTime.TryParse(columns[1], out var orderDate))
			{
				_logger.LogWarning($"Invalid OrderDate: {columns[1]}");
				return true;
			}

			if (!decimal.TryParse(columns[4], out var amount))
			{
				_logger.LogWarning($"Invalid Amount: {columns[4]}");
				return true;
			}

			return false;
		}
	}
}