using System.Text;
using System.Text.Json;
using AzureDataPlatform.Core;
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

		[Test]
		public async Task ReadAsync_WhenJsonContainsValidRecords_ReturnsAllRecordsAsync()
		{
			// Arrange
			var records = new[]
			{
				new SalesRecord
				{
					OrderId = "ORD-1",
					OrderDate = DateTime.UtcNow,
					CustomerId = "C1",
					ProductId = "P1",
					Amount = 100,
					Currency = "USD"
				},
				new SalesRecord
				{
					OrderId = "ORD-2",
					OrderDate = DateTime.UtcNow,
					CustomerId = "C2",
					ProductId = "P2",
					Amount = 50,
					Currency = "EUR"
				}
			};

			using var stream = CreateJsonStream(records);

			// Act
			var result = await ReadAllAsync(_ingestor.ReadAsync(stream));

			// Assert
			Assert.Multiple(() =>
			{
				Assert.That(result, Has.Count.EqualTo(2));
				Assert.That(result[0].OrderId, Is.EqualTo("ORD-1"));
				Assert.That(result[1].OrderId, Is.EqualTo("ORD-2"));
			});
		}

		[Test]
		public async Task ReadAsync_WhenSomeRecordsAreInvalid_FiltersThemOutAsync()
		{
			// Arrange
			var records = new[]
			{
				new SalesRecord
				{
					OrderId = "VALID",
					OrderDate = DateTime.UtcNow,
					CustomerId = "C1",
					ProductId = "P1",
					Amount = 100,
					Currency = "USD"
				},
				new SalesRecord
				{
					OrderId = "",
					OrderDate = DateTime.UtcNow,
					CustomerId = "C2",
					ProductId = "P2",
					Amount = 100,
					Currency = "USD"
				},
				new SalesRecord
				{
					OrderId = "NEGATIVE",
					OrderDate = DateTime.UtcNow,
					CustomerId = "C3",
					ProductId = "P3",
					Amount = -5,
					Currency = "USD"
				}
			};

			using var stream = CreateJsonStream(records);

			// Act
			var result = await ReadAllAsync(_ingestor.ReadAsync(stream));

			// Assert
			Assert.Multiple(() =>
			{
				Assert.That(result, Has.Count.EqualTo(1));
				Assert.That(result[0].OrderId, Is.EqualTo("VALID"));
			});
		}

		[Test]
		public async Task ReadAsync_WhenJsonIsNull_ReturnsNoRecordsAsync()
		{
			// Arrange
			using var stream = new MemoryStream(Encoding.UTF8.GetBytes("null"));

			// Act
			var result = await ReadAllAsync(_ingestor.ReadAsync(stream));

			// Assert
			Assert.That(result, Is.Empty);
		}

		[Test]
		public async Task ReadAsync_WhenRecordIsInvalid_LogsWarningAsync()
		{
			// Arrange
			var records = new[]
			{
				new SalesRecord
				{
					OrderId = "",
					OrderDate = DateTime.UtcNow,
					CustomerId = "C1",
					ProductId = "P1",
					Amount = 100,
					Currency = "USD"
				}
			};

			using var stream = CreateJsonStream(records);

			// Act
			await ReadAllAsync(_ingestor.ReadAsync(stream));

			// Assert
			_loggerMock.Verify(
				x => x.Log(
					LogLevel.Warning,
					It.IsAny<EventId>(),
					It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Empty OrderId")),
					It.IsAny<Exception>(),
					It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Once);
		}

		private static MemoryStream CreateJsonStream<T>(T data)
		{
			var json = JsonSerializer.Serialize(data);
			return new(Encoding.UTF8.GetBytes(json));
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