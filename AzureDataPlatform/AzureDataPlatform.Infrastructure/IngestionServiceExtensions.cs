using AzureDataPlatform.Core;
using Microsoft.Extensions.DependencyInjection;

namespace AzureDataPlatform.Infrastructure
{
	public static class IngestionServiceExtensions
	{
		public static IServiceCollection AddSalesIngestion(this IServiceCollection services, string apiUri)
		{
			services.AddSingleton<IDataIngestor<SalesRecord>, JsonSalesRecordIngestor>();

			services.AddTransient<IDataSource>(sp =>
			{
				var factory = sp.GetRequiredService<IHttpClientFactory>();
				var client = factory.CreateClient("ApiClient");
				return new HttpDataSource(client, apiUri);
			});

			services.AddTransient<IngestionPipeline<SalesRecord>>();

			return services;
		}
	}
}