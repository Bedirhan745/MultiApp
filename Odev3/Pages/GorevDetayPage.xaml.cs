using Odev3.Models;
using Odev3.Services;

namespace Odev3.Pages;

public partial class GorevDetayPage : ContentPage
{
    private readonly TaskDatabaseService _databaseService = new();
    private readonly TaskItem _gorev;

    public GorevDetayPage(TaskItem gorev)
    {
        InitializeComponent();
        _gorev = gorev;
        LoadGorev();
    }


    private void LoadGorev()
    {
        txtBaslik.Text = _gorev.Baslik;
        txtDetay.Text = _gorev.Detay;
        dpTarih.Date = _gorev.Tarih;
        tpSaat.Time = _gorev.Saat;
        chkTamamlandi.IsChecked = _gorev.Tamamlandi;
    }

    private async void OnTamamClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBaslik.Text))
        {
            await DisplayAlert("Hata", "Lütfen görev başlığını girin.", "Tamam");
            return;
        }

        _gorev.Baslik = txtBaslik.Text.Trim();
        _gorev.Detay = txtDetay.Text?.Trim() ?? "";
        _gorev.Tarih = dpTarih.Date;
        _gorev.Saat = tpSaat.Time;
        _gorev.Tamamlandi = chkTamamlandi.IsChecked;

        await _databaseService.SaveTaskAsync(_gorev);
        await Navigation.PopAsync();
    }

    private async void OnIptalClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
