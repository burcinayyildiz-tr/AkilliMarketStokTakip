namespace AkilliStokTakip.Models;

public class Kategori : IKimlikliKayit
{
    private string _kategoriAdi = string.Empty;
    private string _reyonKodu = string.Empty;

    public int KategoriId { get; set; }
    public int Id => KategoriId;

    public string KategoriAdi
    {
        get => _kategoriAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kategori adı boş olamaz.");
            _kategoriAdi = value.Trim();
        }
    }

    public string ReyonKodu
    {
        get => _reyonKodu;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Reyon kodu boş olamaz.");
            _reyonKodu = value.Trim().ToUpperInvariant();
        }
    }

    public string? Aciklama { get; set; }

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

    public string OzetBilgi() => $"{ReyonKodu} - {KategoriAdi}";
}