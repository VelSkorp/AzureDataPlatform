using System.Text;
using AzureDataPlatform.Core;
using Microsoft.Extensions.Logging;
using Moq;

namespace AzureDataPlatform.Tests
{
	[TestFixture]
	public class CsvSalesRecordIngestorTests
	{
		private Mock<ILogger<CsvSalesRecordIngestor>> _loggerMock;
		private CsvSalesRecordIngestor _ingestor;

		[SetUp]
		public void SetUp()
		{
			_loggerMock = new Mock<ILogger<CsvSalesRecordIngestor>>();
			_ingestor = new CsvSalesRecordIngestor(_loggerMock.Object);
		}

		[Test]
		public async Task Read_ValidCsv_ReturnsRecordsAsync()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
1,2026-01-15,C123,P456,100.50,USD
2,2026-01-16,C124,P457,200.00,EUR";

			using var stream = CreateStream(csv);

			var records = await _ingestor.ReadAsync(stream).ToListAsync();

			Assert.Multiple(() =>
			{
				Assert.That(records, Has.Count.EqualTo(2));
				Assert.That(records[0].OrderId, Is.EqualTo("1"));
				Assert.That(records[0].Amount, Is.EqualTo(100.50m));
				Assert.That(records[1].Currency, Is.EqualTo("EUR"));
			});
		}

		[Test]
		public async Task Read_InvalidCsvLine_SkipsRecordAsync()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
1,InvalidDate,C123,P456,100.50,USD";

			using var stream = CreateStream(csv);

			var records = await _ingestor.ReadAsync(stream).ToListAsync();

			Assert.That(records, Is.Empty);
		}

		[Test]
		public async Task Read_CsvWithQuotesAndComma_ReturnsCorrectRecordsAsync()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
1,2026-01-15,C123,""P,456"",100.50,USD
2,2026-01-16,C124,P457,200.00,EUR";

			using var stream = CreateStream(csv);

			var records = await _ingestor.ReadAsync(stream).ToListAsync();

			Assert.Multiple(() =>
			{
				Assert.That(records, Has.Count.EqualTo(2));
				Assert.That(records[0].ProductId, Is.EqualTo("P,456"));
				Assert.That(records[1].ProductId, Is.EqualTo("P457"));
			});
		}

		[Test]
		public async Task Read_RecordWithEmptyOrderId_IsFilteredOutAsync()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
,2026-01-15,C123,P456,100.50,USD";

			using var stream = CreateStream(csv);

			var records = await _ingestor.ReadAsync(stream).ToListAsync();

			Assert.That(records, Is.Empty);
		}

		[Test]
		public async Task Read_RecordWithNegativeAmount_IsFilteredOutAsync()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
1,2026-01-15,C123,P456,-10,USD";

			using var stream = CreateStream(csv);

			var records = await _ingestor.ReadAsync(stream).ToListAsync();

			Assert.That(records, Is.Empty);
		}

		[Test]
		public async Task Read_CsvWithBlankLines_IgnoresBlankLinesAsync()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency

1,2026-01-15,C123,P456,100.50,USD

";

			using var stream = CreateStream(csv);

			var records = await _ingestor.ReadAsync(stream).ToListAsync();

			Assert.That(records, Has.Count.EqualTo(1));
		}

		[Test]
		public async Task Read_WhenBadCsvRowOccurs_LogsWarningAsync()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
1,2026-01-15,C123,P456,100.50,USD
2,not-a-date,C124,P457,200.00,EUR";

			using var stream = CreateStream(csv);

			_ = await _ingestor.ReadAsync(stream).ToListAsync();

			_loggerMock.Verify(
				x => x.Log(
					LogLevel.Warning,
					It.IsAny<EventId>(),
					It.Is<It.IsAnyType>((v, _) =>
						v.ToString()!.Contains("Bad CSV data found on row")),
					It.IsAny<Exception>(),
					It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Once);
		}

		[Test]
		public void Read_WhenCancelled_ThrowsOperationCanceledException()
		{
			var csv = @"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
1,2026-01-15,C123,P456,100.50,USD";

			using var stream = CreateStream(csv);
			using var cts = new CancellationTokenSource();
			cts.Cancel();

			Assert.ThrowsAsync<OperationCanceledException>(async () =>
			{
				await _ingestor.ReadAsync(stream, cts.Token).ToListAsync();
			});
		}

		private static MemoryStream CreateStream(string content)
		{
			return new(Encoding.UTF8.GetBytes(content));
		}
	}
}