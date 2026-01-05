using System.Text.Json;
using Odev3.Helpers;
using Odev3.Models;

namespace Odev3.Services;

public class CurrencyService
{
    private readonly HttpClient _httpClient = new();

    public async Task<Dictionary<string, CurrencyItem>> GetCurrenciesAsync()
    {
        var response = await _httpClient.GetStringAsync(ApiEndpoints.Truncgil);

        var rawData = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(response);

        var result = new Dictionary<string, CurrencyItem>();

        foreach (var item in rawData)
        {
            if (item.Value.ValueKind == JsonValueKind.Object)
            {
                var currency = item.Value.Deserialize<CurrencyItem>();
                result.Add(item.Key, currency);
            }
        }

        return result;
    }
}