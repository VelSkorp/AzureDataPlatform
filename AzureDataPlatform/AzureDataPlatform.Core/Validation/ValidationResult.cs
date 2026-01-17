namespace AzureDataPlatform.Core
{
	public sealed record ValidationResult(bool IsValid, IReadOnlyCollection<ValidationError> Errors)
	{
		public static ValidationResult Success()
		{
			return new(true, []);
		}

		public static ValidationResult Failure(params ValidationError[] errors)
		{
			return new(false, errors);
		}
	}
}