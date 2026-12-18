namespace AkilliStokTakip.Services;

public class StokOzetSatiri
{
    public int SubeStokId { get; set; }
    public int SubeId { get; set; }
    public string SubeAdi { get; set; } = string.Empty;
    public int UrunId { get; set; }
    public string Barkod { get; set; } = string.Empty;
    public string UrunAdi { get; set; } = string.Empty;
    public string KategoriAdi { get; set; } = string.Empty;
    public int MevcutMiktar { get; set; }
    public int KritikStokEsigi { get; set; }
    public decimal BirimFiyat { get; set; }
    public bool KritikMi => MevcutMiktar <= KritikStokEsigi;
    public string StokDurumu => KritikMi ? "KRİTİK" : "Normal";
}
