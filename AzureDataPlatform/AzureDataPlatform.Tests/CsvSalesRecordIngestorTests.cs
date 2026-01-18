using System.Text;
using AzureDataPlatform.Infrastructure;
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

		[TestCase(",2026-01-15,C1,P1,100,USD", TestName = "Empty OrderId")]
		[TestCase("1,0001-01-01,C1,P1,100,USD", TestName = "Default OrderDate")]
		[TestCase("1,2099-01-01,C1,P1,100,USD", TestName = "Future OrderDate")]
		[TestCase("1,2026-01-15,,P1,100,USD", TestName = "Empty CustomerId")]
		[TestCase("1,2026-01-15,C1,,100,USD", TestName = "Empty ProductId")]
		[TestCase("1,2026-01-15,C1,P1,-10,USD", TestName = "Negative Amount")]
		[TestCase("1,2026-01-15,C1,P1,100,", TestName = "Empty Currency")]
		[TestCase("1,2026-01-15,C1,P1,100,US", TestName = "Invalid Currency")]
		public async Task Read_CsvWithInvalidBusinessData_FiltersRecordAsync(string csvLine)
		{
			var csv = $@"OrderId,OrderDate,CustomerId,ProductId,Amount,Currency
{csvLine}";

			using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

			var records = await _ingestor.ReadAsync(stream).ToListAsync();

			Assert.That(records, Is.Empty);
		}
	}
}