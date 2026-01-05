using SQLite;

namespace Odev3.Models;

[Table("Tasks")]
public class TaskItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(200)]
    public string Baslik { get; set; } = string.Empty;

    public string Detay { get; set; } = string.Empty;

    public DateTime Tarih { get; set; } = DateTime.Now;

    public TimeSpan Saat { get; set; } = DateTime.Now.TimeOfDay;

    public bool Tamamlandi { get; set; } = false;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    // XAML binding için formatlanmış tarih-saat
    [Ignore]
    public string TarihSaatText => $"{Tarih:dd.MM.yyyy} {Saat:hh\\:mm}";
}

