using AzureDataPlatform.Core;

namespace AzureDataPlatform.Infrastructure
{
	public sealed class FileDataSource(string path) : IDataSource
	{
		public string SourceName => _path;

		private readonly string _path = path;

		public Task<Stream> OpenAsync(CancellationToken cancellationToken = default)
		{
			return Task.FromResult<Stream>(File.OpenRead(_path));
		}
	}
}