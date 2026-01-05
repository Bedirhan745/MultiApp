using System.Text.Json;
using Odev3.Models;

namespace Odev3.Services;

public class StorageService
{
    private readonly string _storagePath;
    private const string FileName = "kayitli_sehirler.json";

    public StorageService()
    {
        // MAUI için uygun dosya yolu
        var appDataPath = FileSystem.AppDataDirectory;
        _storagePath = Path.Combine(appDataPath, FileName);
    }

    public async Task<List<string>> LoadCitiesAsync()
    {
        try
        {
            if (!File.Exists(_storagePath))
                return new List<string>();

            var json = await File.ReadAllTextAsync(_storagePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<string>();

            var data = JsonSerializer.Deserialize<KayitliSehirler>(json);
            return data?.Sehirler ?? new List<string>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Şehirler yüklenirken hata: {ex.Message}");
            return new List<string>();
        }
    }

    public async Task SaveCitiesAsync(List<string> cities)
    {
        try
        {
            var data = new KayitliSehirler { Sehirler = cities };
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            await File.WriteAllTextAsync(_storagePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Şehirler kaydedilirken hata: {ex.Message}");
        }
    }
}

