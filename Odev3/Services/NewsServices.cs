using System.Xml.Linq;
using Odev3.Models;

namespace Odev3.Services;

public static class NewsServices
{
    private static readonly HttpClient _httpClient = new();

    public static async Task<List<Item>> GetCategoryNews(NewsCategory category)
    {
        try
        {
            var response = await _httpClient.GetStringAsync(category.Url);
            var doc = XDocument.Parse(response);

            XNamespace ns = "http://www.w3.org/2005/Atom";
            var items = new List<Item>();

            // RSS formatı için
            var rssItems = doc.Descendants("item");
            
            foreach (var rssItem in rssItems)
            {
                var item = new Item
                {
                    title = rssItem.Element("title")?.Value ?? "",
                    link = rssItem.Element("link")?.Value ?? "",
                    pubDate = rssItem.Element("pubDate")?.Value ?? "",
                    guid = rssItem.Element("guid")?.Value ?? "",
                    author = rssItem.Element("author")?.Value ?? "",
                };

                // Description
                var descriptionElement = rssItem.Element("description");
                if (descriptionElement != null)
                {
                    item.description = new Description
                    {
                        cdatasection = descriptionElement.Value
                    };
                }

                // Enclosure (resim)
                var enclosureElement = rssItem.Element("enclosure");
                if (enclosureElement != null)
                {
                    item.enclosure = new Enclosure
                    {
                        url = enclosureElement.Attribute("url")?.Value ?? "",
                        type = enclosureElement.Attribute("type")?.Value ?? "",
                        length = enclosureElement.Attribute("length")?.Value ?? ""
                    };
                }

                // Media content
                XNamespace media = "http://search.yahoo.com/mrss/";
                var mediaContent = rssItem.Element(media + "content");
                if (mediaContent != null)
                {
                    item.mediacontent = new MediaContent
                    {
                        url = mediaContent.Attribute("url")?.Value ?? "",
                        type = mediaContent.Attribute("type")?.Value ?? "",
                        expression = mediaContent.Attribute("expression")?.Value ?? "",
                        width = mediaContent.Attribute("width")?.Value ?? "",
                        height = mediaContent.Attribute("height")?.Value ?? ""
                    };
                }

                // Content encoded
                XNamespace content = "http://purl.org/rss/1.0/modules/content/";
                var contentEncoded = rssItem.Element(content + "encoded");
                if (contentEncoded != null)
                {
                    item.contentencoded = new ContentEncoded
                    {
                        cdatasection = contentEncoded.Value
                    };
                }

                items.Add(item);
            }

            return items;
        }
        catch (Exception ex)
        {
            // Hata durumunda boş liste döndür
            System.Diagnostics.Debug.WriteLine($"Haber yükleme hatası: {ex.Message}");
            return new List<Item>();
        }
    }
}

