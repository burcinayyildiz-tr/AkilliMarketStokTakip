namespace AkilliStokTakip.Models;

public class Sube : IKimlikliKayit
{
    private string _subeKodu = string.Empty;
    private string _subeAdi = string.Empty;
    private string _sehir = string.Empty;
    private string _adres = string.Empty;

    public int SubeId { get; set; }
    public int Id => SubeId;

    public string SubeKodu
    {
        get => _subeKodu;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Şube kodu boş olamaz.");
            _subeKodu = value.Trim().ToUpperInvariant();
        }
    }

    public string SubeAdi
    {
        get => _subeAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Şube adı boş olamaz.");
            _subeAdi = value.Trim();
        }
    }

    public string Sehir
    {
        get => _sehir;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Şehir adı boş olamaz.");
            _sehir = value.Trim();
        }
    }

    public string Adres
    {
        get => _adres;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Adres boş olamaz.");
            _adres = value.Trim();
        }
    }

    public bool AktifMi { get; set; } = true;

    public ICollection<SubeStok> SubeStoklari { get; set; } = new List<SubeStok>();
    public ICollection<StokHareketi> StokHareketleri { get; set; } = new List<StokHareketi>();

    public string OzetBilgi() => $"{SubeKodu} - {SubeAdi} ({Sehir})";
}