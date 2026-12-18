namespace AkilliStokTakip.Models;

public class Tedarikci : IKimlikliKayit
{
    private string _firmaAdi = string.Empty;

    public int TedarikciId { get; set; }
    public int Id => TedarikciId;

    public string FirmaAdi
    {
        get => _firmaAdi;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tedarikçi firma adı boş olamaz.");
            _firmaAdi = value.Trim();
        }
    }

    public string? Telefon { get; set; }
    public string? Eposta { get; set; }
    public string? Adres { get; set; }

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

    public string OzetBilgi() => FirmaAdi;
}
