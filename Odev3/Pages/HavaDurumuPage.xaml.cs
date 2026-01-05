using System.Collections.ObjectModel;
using Odev3.Models;
using Odev3.Services;

namespace Odev3.Pages;

public partial class HavaDurumuPage : ContentPage
{
    private readonly WeatherService _weatherService = new();
    private readonly StorageService _storageService = new();
    private ObservableCollection<SehirHavaDurumu> _sehirler = new();
    private SehirHavaDurumu? _seciliSehir;

    public HavaDurumuPage()
    {
        InitializeComponent();
        lstSehirler.ItemsSource = _sehirler;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadKayitliSehirlerAsync();
    }

    private async Task LoadKayitliSehirlerAsync()
    {
        var sehirIsimleri = await _storageService.LoadCitiesAsync();
        _sehirler.Clear();
        
        foreach (var sehirAdi in sehirIsimleri)
        {
            _sehirler.Add(new SehirHavaDurumu { Name = sehirAdi });
        }
    }

    private async Task SaveKayitliSehirlerAsync()
    {
        var sehirIsimleri = _sehirler.Select(s => s.Name).ToList();
        await _storageService.SaveCitiesAsync(sehirIsimleri);
    }

    private void OnSehirTextChanged(object? sender, TextChangedEventArgs e)
    {
        btnEkle.IsEnabled = !string.IsNullOrWhiteSpace(txtSehir.Text);
    }

    private async void OnSehirEkle(object? sender, EventArgs e)
    {
        var sehirAdi = txtSehir.Text?.Trim();
        if (string.IsNullOrWhiteSpace(sehirAdi))
            return;

        // Aynı şehir zaten ekli mi kontrol et
        if (_sehirler.Any(s => s.Name.Equals(sehirAdi, StringComparison.OrdinalIgnoreCase)))
        {
            await DisplayAlert("Uyarı", "Bu şehir zaten eklenmiş.", "Tamam");
            return;
        }

        var yeniSehir = new SehirHavaDurumu { Name = sehirAdi };
        _sehirler.Add(yeniSehir);
        txtSehir.Text = string.Empty;

        await SaveKayitliSehirlerAsync();
    }

    private async void OnSehirSecildi(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is SehirHavaDurumu sehir)
        {
            _seciliSehir = sehir;
            await LoadHavaDurumuAsync(sehir);
        }
    }

    private async void OnSehirSil(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is SehirHavaDurumu sehir)
        {
            var onay = await DisplayAlert("Sil", $"{sehir.Name} şehrini silmek istediğinize emin misiniz?", "Evet", "Hayır");
            if (onay)
            {
                _sehirler.Remove(sehir);
                await SaveKayitliSehirlerAsync();

                // Eğer silinen şehir seçiliyse, listeyi temizle
                if (_seciliSehir == sehir)
                {
                    _seciliSehir = null;
                    lstHavaDurumu.ItemsSource = null;
                    lblSehirBaslik.Text = "Bir şehir seçin";
                }
            }
        }
    }

    private async Task LoadHavaDurumuAsync(SehirHavaDurumu sehir)
    {
        loader.IsVisible = true;
        loader.IsRunning = true;
        lblSehirBaslik.Text = $"{sehir.Name} - Hava Durumu";

        try
        {
            var havaDurumuListesi = await _weatherService.GetWeatherDataAsync(sehir);
            lstHavaDurumu.ItemsSource = havaDurumuListesi;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Hava durumu alınırken bir hata oluştu: {ex.Message}", "Tamam");
            lstHavaDurumu.ItemsSource = null;
        }
        finally
        {
            loader.IsRunning = false;
            loader.IsVisible = false;
        }
    }
}
