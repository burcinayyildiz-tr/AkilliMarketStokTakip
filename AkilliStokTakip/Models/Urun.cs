namespace AkilliStokTakip.Models;

public class Urun : IKimlikliKayit
{
    private string _barkod = string.Empty;
    private string _urunAdi = string.Empty;
    private decimal _birimFiyat;
    private int _kritikStokEsigi;

    public int UrunId { get; set; }
    public int Id => UrunId;

    public string Barkod
    {
        get => _barkod;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Barkod boş olamaz.");
            _barkod = value.Trim();
        }
    }

    public string UrunAdi
    {
        get => _urunAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ürün adı boş olamaz.");
            _urunAdi = value.Trim();
        }
    }

    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

    public int TedarikciId { get; set; }
    public Tedarikci? Tedarikci { get; set; }

    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(BirimFiyat), "Birim fiyat negatif olamaz.");
            _birimFiyat = value;
        }
    }

    public int KritikStokEsigi
    {
        get => _kritikStokEsigi;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(KritikStokEsigi), "Kritik stok eşiği negatif olamaz.");
            _kritikStokEsigi = value;
        }
    }

    public ICollection<SubeStok> SubeStoklari { get; set; } = new List<SubeStok>();
    public ICollection<StokHareketi> StokHareketleri { get; set; } = new List<StokHareketi>();

    public bool KritikSeviyedeMi(int mevcutMiktar) => mevcutMiktar <= KritikStokEsigi;

    public string OzetBilgi() => $"{Barkod} - {UrunAdi} ({BirimFiyat:C2})";
}