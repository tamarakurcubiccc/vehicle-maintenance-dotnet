using System.Net;
using System.Net.Http.Json;

namespace Infrastructure.Suppliers
{
    public class SupplierClient
    {
        private readonly HttpClient httpClient;

        public SupplierClient(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        // one call for many parts: POST /prices
        public async Task<List<SupplierPriceDto>> GetPricesAsync(IEnumerable<string> codes, int delayMs,
            CancellationToken cancellationToken)
        {
            var response = await httpClient.PostAsJsonAsync(
                WithDelay("prices", delayMs),
                new { codes = codes.ToList() },
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var prices = await response.Content.ReadFromJsonAsync<List<SupplierPriceDto>>(cancellationToken);
            return prices ?? [];
        }

        // one call for one part: GET /prices/{code}
        public async Task<SupplierPriceDto?> GetPriceAsync(string code, int delayMs,
            CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync(WithDelay($"prices/{code}", delayMs), cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SupplierPriceDto>(cancellationToken);
        }

        // adds ?delayMs=... only when a delay is requested (experiment)
        private static string WithDelay(string url, int delayMs)
        {
            return delayMs > 0 ? $"{url}?delayMs={delayMs}" : url;
        }
    }
}