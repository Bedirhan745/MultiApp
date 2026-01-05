using System.Text.Json.Serialization;

namespace Odev3.Models;

public class CurrencyItem
{
    [JsonPropertyName("Alis")]
    public string Alis { get; set; }

    [JsonPropertyName("Satis")]
    public string Satis { get; set; }

    [JsonPropertyName("Degisim")]
    public string Degisim { get; set; }

    [JsonPropertyName("Yon")]
    public string Yon { get; set; }
}
