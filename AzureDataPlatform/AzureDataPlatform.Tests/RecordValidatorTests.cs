using AzureDataPlatform.Core;

namespace AzureDataPlatform.Tests
{
	[TestFixture]
	public class RecordValidatorTests
	{
		private static IEnumerable<TestCaseData> EmptyOrderIdCases()
		{
			yield return new TestCaseData("", ValidationError.EmptyOrderId);
			yield return new TestCaseData(null, ValidationError.EmptyOrderId);
		}

		[Test, TestCaseSource(nameof(EmptyOrderIdCases))]
		public void Validate_EmptyOrderId_ReturnsError(string orderId, ValidationError error)
		{
			var record = ValidRecord() with { OrderId = orderId };

			var result = RecordValidator.Validate(record);

			Assert.Multiple(() =>
			{
				Assert.That(result.IsValid, Is.False);
				Assert.That(result.Errors, Contains.Item(error));
			});
		}

		[TestCase(0)]
		[TestCase(-10)]
		public void Validate_InvalidAmount_ReturnsError(decimal amount)
		{
			var record = ValidRecord() with { Amount = amount };

			var result = RecordValidator.Validate(record);

			Assert.That(result.Errors, Contains.Item(ValidationError.InvalidAmount));
		}

		[Test]
		public void Validate_FutureOrderDate_ReturnsError()
		{
			var record = ValidRecord() with
			{
				OrderDate = DateTime.UtcNow.AddDays(1)
			};

			var result = RecordValidator.Validate(record);

			Assert.That(result.Errors, Contains.Item(ValidationError.FutureOrderDate));
		}

		[Test]
		public void Validate_WhenRecordIsValid_ReturnsSuccess()
		{
			var result = RecordValidator.Validate(ValidRecord());

			Assert.Multiple(() =>
			{
				Assert.That(result.IsValid, Is.True);
				Assert.That(result.Errors, Is.Empty);
			});
		}

		private static SalesRecord ValidRecord() =>
			new()
			{
				OrderId = "ORD-1",
				OrderDate = DateTime.UtcNow.AddDays(-1),
				CustomerId = "CUST-1",
				ProductId = "PROD-1",
				Amount = 100,
				Currency = "USD"
			};
	}
}