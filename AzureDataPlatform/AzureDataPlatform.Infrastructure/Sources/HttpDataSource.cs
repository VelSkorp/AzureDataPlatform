using AzureDataPlatform.Core;

namespace AzureDataPlatform.Infrastructure
{
	public sealed class HttpDataSource(HttpClient httpClient, string url) : IDataSource
	{
		public string SourceName => _url;

		private readonly HttpClient _httpClient = httpClient;
		private readonly string _url = url;

		public async Task<Stream> OpenAsync(CancellationToken cancellationToken = default)
		{
			var responce = await _httpClient.GetAsync(_url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
			responce.EnsureSuccessStatusCode();
			return await responce.Content.ReadAsStreamAsync(cancellationToken);
		}
	}
}