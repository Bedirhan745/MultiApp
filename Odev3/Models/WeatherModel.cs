using Odev3.Helpers;

namespace Odev3.Models;

public class SehirHavaDurumu
{
    public string Name { get; set; } = string.Empty;
    
    public string Source => $"https://www.mgm.gov.tr/sunum/tahmin-klasik5070.aspx?m={StringHelper.ConvertTurkishChars(Name)}&basla=1&bitir=5&rC=111&rZ=fff";
}

public class HavaDurumuVerisi
{
    public string Sehir { get; set; } = string.Empty;
    public string Tarih { get; set; } = string.Empty;
    public string Durum { get; set; } = string.Empty;
    public string MaxSicaklik { get; set; } = string.Empty;
    public string MinSicaklik { get; set; } = string.Empty;
    public string Nem { get; set; } = string.Empty;
    public string Ruzgar { get; set; } = string.Empty;
    public string Gorus { get; set; } = string.Empty;
}

public class KayitliSehirler
{
    public List<string> Sehirler { get; set; } = new List<string>();
}

