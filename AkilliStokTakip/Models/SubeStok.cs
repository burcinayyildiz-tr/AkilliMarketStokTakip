namespace AkilliStokTakip.Models;

public class SubeStok
{
    private int _miktar;

    public int SubeStokId { get; set; }

    public int SubeId { get; set; }
    public Sube? Sube { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public int Miktar
    {
        get => _miktar;
        set
        {
            if (value < 0)
                throw new InvalidOperationException("Stok miktarı sıfırın altına düşemez.");
            _miktar = value;
        }
    }

    public DateTime SonGuncellemeTarihi { get; set; } = DateTime.Now;
}
