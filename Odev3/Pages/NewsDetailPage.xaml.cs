using Odev3.Models;

namespace Odev3.Pages;

public partial class NewsDetailPage : ContentPage
{
    private readonly Item _newsItem;

    public NewsDetailPage(Item newsItem)
    {
        InitializeComponent();
        _newsItem = newsItem;
        LoadNews();
    }

    private void LoadNews()
    {
        if (_newsItem == null) return;

        lblTitle.Text = _newsItem.title ?? "";
        lblDate.Text = _newsItem.pubDate ?? "";

        // Resim URL'sini ayarla
        string imageUrl = "";
        if (_newsItem.enclosure != null && !string.IsNullOrEmpty(_newsItem.enclosure.url))
        {
            imageUrl = _newsItem.enclosure.url;
        }
        else if (_newsItem.mediacontent != null && !string.IsNullOrEmpty(_newsItem.mediacontent.url))
        {
            imageUrl = _newsItem.mediacontent.url;
        }

        if (!string.IsNullOrEmpty(imageUrl))
        {
            imgNews.Source = imageUrl;
        }
        else
        {
            imgNews.IsVisible = false;
        }

        // Description
        string description = "";
        if (_newsItem.description != null && !string.IsNullOrEmpty(_newsItem.description.cdatasection))
        {
            description = _newsItem.description.cdatasection;
        }
        else if (_newsItem.contentencoded != null && !string.IsNullOrEmpty(_newsItem.contentencoded.cdatasection))
        {
            description = _newsItem.contentencoded.cdatasection;
        }

        lblDescription.Text = description;
    }

    private async void OpenNewsLink(object sender, EventArgs e)
    {
        if (_newsItem != null && !string.IsNullOrEmpty(_newsItem.link))
        {
            try
            {
                await Launcher.OpenAsync(new Uri(_newsItem.link));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Haber açılamadı: {ex.Message}", "Tamam");
            }
        }
    }
}

