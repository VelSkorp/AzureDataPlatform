namespace AzureDataPlatform.Core
{
	public enum ValidationError
	{
		EmptyOrderId,
		InvalidOrderDate,
		FutureOrderDate,
		EmptyCustomerId,
		EmptyProductId,
		InvalidAmount,
		SuspiciousAmount,
		InvalidCurrency
	}
}