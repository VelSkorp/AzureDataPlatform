namespace AzureDataPlatform.Core
{
	public sealed class HttpDataSource : IDataSource
	{
		public string SourceName => _url;

		private readonly HttpClient _httpClient;
		private readonly string _url;

		public HttpDataSource(HttpClient httpClient, string url)
		{
			_httpClient = httpClient;
			_url = url;
		}

		public async Task<Stream> OpenAsync(CancellationToken cancellationToken = default)
		{
			var responce = await _httpClient.GetAsync(_url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
			responce.EnsureSuccessStatusCode();
			return await responce.Content.ReadAsStreamAsync(cancellationToken);
		}
	}
}