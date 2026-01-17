namespace AzureDataPlatform.Core
{
	public sealed record SalesRecord
	{
		public required string OrderId { get; init; }
		public required DateTime OrderDate { get; init; }
		public required string CustomerId { get; init; }
		public required string ProductId { get; init; }
		public required decimal Amount { get; init; }
		public required string Currency { get; init; }
	}
}