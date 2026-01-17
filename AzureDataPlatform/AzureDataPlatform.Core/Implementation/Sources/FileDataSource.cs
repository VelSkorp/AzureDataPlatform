namespace AzureDataPlatform.Core
{
	public sealed class FileDataSource : IDataSource
	{
		public string SourceName => _path;

		private readonly string _path;

		public FileDataSource(string path)
		{
			_path = path;
		}

		public Task<Stream> OpenAsync(CancellationToken cancellationToken = default)
		{
			return Task.FromResult<Stream>(File.OpenRead(_path));
		}
	}
}