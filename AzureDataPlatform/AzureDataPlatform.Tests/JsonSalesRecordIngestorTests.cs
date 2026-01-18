using System.Text;
using System.Text.Json;
using AzureDataPlatform.Core;
using AzureDataPlatform.Infrastructure;
using Microsoft.Extensions.Logging;
using Moq;

namespace AzureDataPlatform.Tests
{
	[TestFixture]
	public class JsonSalesRecordIngestorTests
	{
		private Mock<ILogger<JsonSalesRecordIngestor>> _loggerMock;
		private JsonSalesRecordIngestor _ingestor;

		[SetUp]
		public void SetUp()
		{
			_loggerMock = new Mock<ILogger<JsonSalesRecordIngestor>>();
			_ingestor = new JsonSalesRecordIngestor(_loggerMock.Object);
		}

		[TestCase("", 100, "USD", TestName = "Empty OrderId")]
		[TestCase("ORD-1", -10, "USD", TestName = "Negative Amount")]
		[TestCase("ORD-1", 100, "", TestName = "Empty Currency")]
		[TestCase("ORD-1", 100, "EU", TestName = "Invalid Currency")]
		public async Task ReadAsync_WhenJsonContainsInvalidRecords_FiltersThemOutAsync(string orderId, decimal amount, string currency)
		{
			var records = new[]
			{
				new SalesRecord
				{
					OrderId = orderId,
					OrderDate = DateTime.UtcNow.AddDays(-1),
					CustomerId = "C1",
					ProductId = "P1",
					Amount = amount,
					Currency = currency
				}
			};

			using var stream = new MemoryStream(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(records)));

			var result = await ReadAllAsync(_ingestor.ReadAsync(stream));

			Assert.That(result, Is.Empty);
		}

		private static async Task<List<T>> ReadAllAsync<T>(IAsyncEnumerable<T> source)
		{
			var list = new List<T>();
			await foreach (var item in source)
			{
				list.Add(item);
			}

			return list;
		}
	}
}