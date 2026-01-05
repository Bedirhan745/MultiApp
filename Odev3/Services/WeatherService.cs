using System.Text.RegularExpressions;
using Odev3.Helpers;
using Odev3.Models;

namespace Odev3.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient = new();

    public async Task<List<HavaDurumuVerisi>> GetWeatherDataAsync(SehirHavaDurumu sehir)
    {
        try
        {
            var html = await _httpClient.GetStringAsync(sehir.Source);
            return ParseWeatherHtmlSimple(html, sehir.Name);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Hava durumu alınırken hata: {ex.Message}");
            return new List<HavaDurumuVerisi>
            {
                new HavaDurumuVerisi
                {
                    Sehir = sehir.Name,
                    Tarih = DateTime.Now.ToString("dd.MM.yyyy"),
                    Durum = "Veri alınamadı. Lütfen şehir adını kontrol edin.",
                    MaxSicaklik = "-",
                    MinSicaklik = "-"
                }
            };
        }
    }

    private List<HavaDurumuVerisi> ParseWeatherHtmlSimple(string html, string sehirAdi)
    {
        var result = new List<HavaDurumuVerisi>();

        try
        {
            // Basit regex ile tablo verilerini çıkarma
            // MGM sitesi genellikle <table> içinde <tr> satırları kullanıyor
            
            // Tablo içeriğini bul
            var tableMatch = Regex.Match(html, @"<table[^>]*class=""tahmin""[^>]*>(.*?)</table>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            if (!tableMatch.Success)
            {
                // Alternatif tablo pattern'i
                tableMatch = Regex.Match(html, @"<table[^>]*>(.*?)</table>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            }

            if (tableMatch.Success)
            {
                var tableContent = tableMatch.Groups[1].Value;
                
                // Tüm <tr> satırlarını bul (başlık hariç)
                var rowPattern = @"<tr[^>]*>(.*?)</tr>";
                var rowMatches = Regex.Matches(tableContent, rowPattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);

                int dataRowCount = 0;
                foreach (Match rowMatch in rowMatches)
                {
                    if (dataRowCount >= 5) break; // İlk 5 gün

                    var rowHtml = rowMatch.Groups[1].Value;

                    // Tarih: genellikle ilk <td> içinde
                    var tarihMatch = Regex.Match(rowHtml, @"<td[^>]*>(\d{1,2}\.\d{1,2}\.\d{4})</td>", RegexOptions.IgnoreCase);
                    if (!tarihMatch.Success)
                    {
                        tarihMatch = Regex.Match(rowHtml, @"(\d{1,2}\.\d{1,2}\.\d{4})");
                    }

                    var tarih = tarihMatch.Success ? tarihMatch.Groups[1].Value : "";

                    // Sadece tarih içeren satırları al (veri satırları)
                    if (!string.IsNullOrEmpty(tarih) && tarih.Contains("."))
                    {
                        // Durum (hava durumu ikonu alt text'inden)
                        var durumMatch = Regex.Match(rowHtml, @"<img[^>]*alt=""([^""]+)""[^>]*>", RegexOptions.IgnoreCase);
                        var durum = durumMatch.Success ? durumMatch.Groups[1].Value.Trim() : "";

                        // Sıcaklıklar - tüm <td> içindeki sayıları bul
                        var sicaklikMatches = Regex.Matches(rowHtml, @"<td[^>]*>(\d+)\s*°C</td>", RegexOptions.IgnoreCase);
                        var maxSicaklik = "";
                        var minSicaklik = "";

                        if (sicaklikMatches.Count >= 2)
                        {
                            maxSicaklik = sicaklikMatches[0].Groups[1].Value + "°C";
                            minSicaklik = sicaklikMatches[1].Groups[1].Value + "°C";
                        }
                        else if (sicaklikMatches.Count == 1)
                        {
                            maxSicaklik = sicaklikMatches[0].Groups[1].Value + "°C";
                        }

                        // Alternatif: HTML etiketlerinden sayıları çıkar
                        if (string.IsNullOrEmpty(maxSicaklik))
                        {
                            var numberMatches = Regex.Matches(rowHtml, @"(\d+)");
                            if (numberMatches.Count >= 2)
                            {
                                maxSicaklik = numberMatches[0].Groups[1].Value + "°C";
                                minSicaklik = numberMatches[1].Groups[1].Value + "°C";
                            }
                        }

                        result.Add(new HavaDurumuVerisi
                        {
                            Sehir = sehirAdi,
                            Tarih = tarih,
                            Durum = durum,
                            MaxSicaklik = maxSicaklik,
                            MinSicaklik = minSicaklik
                        });

                        dataRowCount++;
                    }
                }
            }

            // Eğer hiç veri bulunamazsa
            if (result.Count == 0)
            {
                // Web sitesine link ver
                result.Add(new HavaDurumuVerisi
                {
                    Sehir = sehirAdi,
                    Tarih = DateTime.Now.ToString("dd.MM.yyyy"),
                    Durum = "Veri parse edilemedi. Lütfen web sitesini kontrol edin: " + $"https://www.mgm.gov.tr/sunum/tahmin-klasik5070.aspx?m={StringHelper.ConvertTurkishChars(sehirAdi)}",
                    MaxSicaklik = "-",
                    MinSicaklik = "-"
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"HTML parse hatası: {ex.Message}");
            result.Add(new HavaDurumuVerisi
            {
                Sehir = sehirAdi,
                Tarih = DateTime.Now.ToString("dd.MM.yyyy"),
                Durum = "Parse hatası: " + ex.Message,
                MaxSicaklik = "-",
                MinSicaklik = "-"
            });
        }

        return result;
    }
}
