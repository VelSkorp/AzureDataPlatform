using AzureDataPlatform.Core;

namespace AzureDataPlatform.Infrastructure
{
	public sealed class HttpDataSource(HttpClient httpClient, string url) : IDataSource
	{
		public string SourceName => url;

		public async Task<Stream> OpenAsync(CancellationToken cancellationToken = default)
		{
			var responce = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
			responce.EnsureSuccessStatusCode();
			return await responce.Content.ReadAsStreamAsync(cancellationToken);
		}
	}
}