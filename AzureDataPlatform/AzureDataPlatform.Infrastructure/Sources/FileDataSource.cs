using AzureDataPlatform.Core;

namespace AzureDataPlatform.Infrastructure
{
	public sealed class FileDataSource(string path) : IDataSource
	{
		public string SourceName => path;

		public Task<Stream> OpenAsync(CancellationToken cancellationToken = default)
		{
			return Task.FromResult<Stream>(File.OpenRead(path));
		}
	}
}