using Microsoft.Extensions.Logging;

namespace AzureDataPlatform.Core
{
	public static class RecordValidation
	{
		public static bool IsValid(SalesRecord record, ILogger logger)
		{
			if (string.IsNullOrWhiteSpace(record.OrderId))
			{
				logger.LogWarning("Empty OrderId");
				return false;
			}

			if (record.Amount <= 0)
			{
				logger.LogWarning($"Invalid Amount: {record.Amount} for OrderId: {record.OrderId}");
				return false;
			}

			return true;
		}
	}
}