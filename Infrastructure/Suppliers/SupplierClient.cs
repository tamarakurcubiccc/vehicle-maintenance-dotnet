using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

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
        public async Task<List<SupplierPriceDto>>GetPricesAsync(IEnumerable<string>codes,CancellationToken cancellationToken)
        {
            var response = await httpClient.PostAsJsonAsync("prices",
                new { codes = codes.ToList() },
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var prices=await response.Content.ReadFromJsonAsync<List<SupplierPriceDto>>(cancellationToken);
            return prices ?? [];
        }

        // one call for one part: GET /prices/{code}
        public async Task<SupplierPriceDto?> GetPriceAsync(string code, CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"prices/{code}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SupplierPriceDto>(cancellationToken);
        }
    }
}
