namespace AzureDataPlatform.Core
{
	public interface IDataIngestor<T>
	{
		public IAsyncEnumerable<T> ReadAsync(Stream source, CancellationToken cancellationToken = default);
	}
}