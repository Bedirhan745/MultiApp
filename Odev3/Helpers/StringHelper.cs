namespace Odev3.Helpers;

public static class StringHelper
{
    /// <summary>
    /// Türkçe karakterleri İngilizce karşılıklarıyla değiştirir
    /// ç->c, Ç->C, ö->o, Ö->O, ş->s, Ş->S, ı->i, İ->I, ü->u, Ü->U, ğ->g, Ğ->G
    /// </summary>
    public static string ConvertTurkishChars(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return text
            .Replace("ç", "c").Replace("Ç", "C")
            .Replace("ö", "o").Replace("Ö", "O")
            .Replace("ş", "s").Replace("Ş", "S")
            .Replace("ı", "i").Replace("İ", "I")
            .Replace("ü", "u").Replace("Ü", "U")
            .Replace("ğ", "g").Replace("Ğ", "G");
    }
}

