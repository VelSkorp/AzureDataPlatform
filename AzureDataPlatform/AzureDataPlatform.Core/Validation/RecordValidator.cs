namespace AzureDataPlatform.Core
{
	public static class RecordValidator
	{
		public static ValidationResult Validate(SalesRecord record)
		{
			var errors = new List<ValidationError>();

			if (string.IsNullOrWhiteSpace(record.OrderId))
				errors.Add(ValidationError.EmptyOrderId);

			if (record.OrderDate == default)
				errors.Add(ValidationError.InvalidOrderDate);
			else if (record.OrderDate > DateTime.UtcNow)
				errors.Add(ValidationError.FutureOrderDate);

			if (string.IsNullOrWhiteSpace(record.CustomerId))
				errors.Add(ValidationError.EmptyCustomerId);

			if (string.IsNullOrWhiteSpace(record.ProductId))
				errors.Add(ValidationError.EmptyProductId);

			if (record.Amount <= 0)
				errors.Add(ValidationError.InvalidAmount);
			else if (record.Amount > 1_000_000)
				errors.Add(ValidationError.SuspiciousAmount);

			if (string.IsNullOrWhiteSpace(record.Currency) || record.Currency.Length != 3)
				errors.Add(ValidationError.InvalidCurrency);

			return errors.Count == 0
				? ValidationResult.Success()
				: ValidationResult.Failure([.. errors]);
		}
	}
}