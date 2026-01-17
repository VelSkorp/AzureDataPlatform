namespace AzureDataPlatform.Core
{
	public interface IDataSource
	{
		public Task<Stream> OpenAsync(CancellationToken cancellationToken = default);
		public string SourceName { get; }
	}
}