using System.Text.Json;
using Odev3.Models;

namespace Odev3.Pages;

public partial class KurlarPage : ContentPage
{
    private const string API_URL = "https://finans.truncgil.com/today.json";
    private bool _loaded;

    public KurlarPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_loaded)
            return;

        _loaded = true;
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        Loader.IsVisible = true;
        Loader.IsRunning = true;

        try
        {
            using HttpClient client = new();
            var json = await client.GetStringAsync(API_URL);

            var list = new List<CurrencyRow>();

            using JsonDocument doc = JsonDocument.Parse(json);

            foreach (var item in doc.RootElement.EnumerateObject())
            {
                // Update_Date gibi string alanlar� atla
                if (item.Value.ValueKind != JsonValueKind.Object)
                    continue;

                var obj = item.Value;

                list.Add(new CurrencyRow
                {
                    Kod = item.Name,
                    Alis = obj.GetProperty("Al��").GetString(),
                    Satis = obj.GetProperty("Sat��").GetString(),
                    Degisim = obj.GetProperty("De�i�im").GetString(),
                    Tur = obj.GetProperty("T�r").GetString()
                });
            }

            CurrencyList.ItemsSource = list;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "OK");
        }
        finally
        {
            Loader.IsRunning = false;
            Loader.IsVisible = false;
        }
    }
}
