namespace AkilliStokTakip.Models;

public class StokHareketi
{
    private string _hareketTipi = "Giris";
    private int _miktar;
    private decimal _birimMaliyet;
    private decimal? _kilogramMiktar;

    public int HareketId { get; set; }

    public int SubeId { get; set; }
    public Sube? Sube { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public string HareketTipi
    {
        get => _hareketTipi;
        set
        {
            string normalized = value?.Trim() ?? string.Empty;
            if (normalized is not ("Giris" or "Satis" or "Iade" or "Fire"))
                throw new ArgumentException("Geçersiz hareket tipi. Yalnızca Giris, Satis, Iade veya Fire olabilir.");
            _hareketTipi = normalized;
        }
    }

    public int Miktar
    {
        get => _miktar;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Miktar), "Hareket miktarı sıfırdan büyük olmalıdır.");
            _miktar = value;
        }
    }

    public decimal? KilogramMiktar
    {
        get => _kilogramMiktar;
        set
        {
            if (value.HasValue && value.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(KilogramMiktar), "Kilogram değeri sıfırdan büyük olmalıdır.");
            _kilogramMiktar = value;
        }
    }

    public decimal BirimMaliyet
    {
        get => _birimMaliyet;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(BirimMaliyet), "Birim maliyet negatif olamaz.");
            _birimMaliyet = value;
        }
    }

    public DateTime IslemTarihi { get; set; } = DateTime.Now;
    public string? Aciklama { get; set; }
}