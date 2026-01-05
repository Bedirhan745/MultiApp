using System.Collections.ObjectModel;
using Odev3.Models;
using Odev3.Services;

namespace Odev3.Pages;

public partial class YapilacaklarPage : ContentPage
{
    private readonly TaskDatabaseService _databaseService = new();
    private ObservableCollection<TaskItem> _gorevler = new();

    public YapilacaklarPage()
    {
        InitializeComponent();
        lstGorevler.ItemsSource = _gorevler;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadGorevlerAsync();
    }

    private async Task LoadGorevlerAsync()
    {
        var gorevler = await _databaseService.GetTasksAsync();
        _gorevler.Clear();
        foreach (var gorev in gorevler)
        {
            _gorevler.Add(gorev);
        }
    }

    private async void OnYeniGorevClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new GorevDetayPage(new TaskItem()));
    }

    private async void OnGorevSecildi(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is TaskItem gorev)
        {
            await Navigation.PushAsync(new GorevDetayPage(gorev));
            lstGorevler.SelectedItem = null;
        }
    }

    private async void OnDuzenleClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is TaskItem gorev)
        {
            await Navigation.PushAsync(new GorevDetayPage(gorev));
        }
    }

    private async void OnSilClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is TaskItem gorev)
        {
            var onay = await DisplayAlert("Sil", $"{gorev.Baslik} görevini silmek istediğinize emin misiniz?", "Evet", "Hayır");
            if (onay)
            {
                await _databaseService.DeleteTaskAsync(gorev);
                await LoadGorevlerAsync();
            }
        }
    }

    private async void OnTamamlandiChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is TaskItem gorev)
        {
            gorev.Tamamlandi = e.Value;
            await _databaseService.SaveTaskAsync(gorev);
            await LoadGorevlerAsync();
        }
    }
}
