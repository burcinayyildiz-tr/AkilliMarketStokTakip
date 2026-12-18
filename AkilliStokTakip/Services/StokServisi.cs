using AkilliStokTakip.Data;
using AkilliStokTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace AkilliStokTakip.Services;

public class StokServisi
{
    private readonly Dictionary<string, StokHareketKurali> _hareketKurallari;

    public static readonly string[] DesteklenenKategoriler =
    [
        "İçecek",
        "Atıştırmalık",
        "Temizlik",
        "Pet",
        "Kişisel Bakım",
        "Manav",
        "Ev Ürünleri",
        "Bakliyat",
        "Pastane"
    ];

    public StokServisi()
    {
        List<StokHareketKurali> kurallar =
        [
            new GirisHareketKurali(),
            new IadeHareketKurali(),
            new SatisHareketKurali(),
            new FireHareketKurali()
        ];

        _hareketKurallari = kurallar.ToDictionary(k => k.HareketTipi, StringComparer.OrdinalIgnoreCase);
    }

    public static bool KategoriKiloGerektirirMi(string? kategoriAdi)
    {
        if (string.IsNullOrWhiteSpace(kategoriAdi))
            return false;

        string norm = kategoriAdi.Trim();
        return norm.Equals("Manav", StringComparison.OrdinalIgnoreCase) ||
               norm.Equals("Bakliyat", StringComparison.OrdinalIgnoreCase) ||
               norm.Equals("Pastane", StringComparison.OrdinalIgnoreCase);
    }

    public void BaslangicVerileriniHazirla()
    {
        try
        {
            using var db = new AkilliMarketDbContext();
            db.Database.EnsureCreated();

            if (!db.Subeler.Any())
            {
                List<Sube> elazigSubeleri =
                [
                    new Sube { SubeKodu = "ELZ-01", SubeAdi = "Elazığ Merkez Şube", Sehir = "Elazığ", Adres = "Merkez / İzzetpaşa Cad. No:14", AktifMi = true },
                    new Sube { SubeKodu = "ELZ-02", SubeAdi = "Kovancılar Şube", Sehir = "Elazığ", Adres = "Kovancılar / Cumhuriyet Cad. No:28", AktifMi = true },
                    new Sube { SubeKodu = "ELZ-03", SubeAdi = "Karakoçan Şube", Sehir = "Elazığ", Adres = "Karakoçan / Hürriyet Cad. No:9", AktifMi = true },
                    new Sube { SubeKodu = "ELZ-04", SubeAdi = "Palu Şube", Sehir = "Elazığ", Adres = "Palu / Kale Mah. Atatürk Cad. No:21", AktifMi = true },
                    new Sube { SubeKodu = "ELZ-05", SubeAdi = "Sivrice Şube", Sehir = "Elazığ", Adres = "Sivrice / Sahil Cad. No:7", AktifMi = true }
                ];
                db.Subeler.AddRange(elazigSubeleri);
                db.SaveChanges();
            }

            List<string> mevcutKategoriAdlari = db.Kategoriler.Select(k => k.KategoriAdi).ToList();
            int reyonSirasi = db.Kategoriler.Count() + 1;
            foreach (string katAd in DesteklenenKategoriler)
            {
                if (!mevcutKategoriAdlari.Any(x => x.Equals(katAd, StringComparison.OrdinalIgnoreCase)))
                {
                    db.Kategoriler.Add(new Kategori
                    {
                        KategoriAdi = katAd,
                        ReyonKodu = $"RY-{reyonSirasi:00}",
                        Aciklama = KategoriKiloGerektirirMi(katAd)
                            ? $"{katAd} reyonu (Kilo / tartım destekli)"
                            : $"{katAd} reyonu (Adet bazlı)"
                    });
                    reyonSirasi++;
                }
            }
            db.SaveChanges();

            if (!db.Tedarikciler.Any())
            {
                List<Tedarikci> tedarikciler =
                [
                    new Tedarikci { FirmaAdi = "Fırat Bölge Gıda & Tedarik", Telefon = "04242000101", Eposta = "siparis@firattedarik.example", Adres = "Elazığ OSB 1. Cad." },
                    new Tedarikci { FirmaAdi = "Harput Hal & Yaş Sebze Meyve", Telefon = "04242000102", Eposta = "manav@harputhal.example", Adres = "Elazığ Merkez Hal Kompleksi" },
                    new Tedarikci { FirmaAdi = "Doğu Temizlik & Ev Gereçleri", Telefon = "04242000103", Eposta = "destek@dogutemizlik.example", Adres = "Elazığ Küçük Sanayi" },
                    new Tedarikci { FirmaAdi = "Anadolu Pastane & Bakliyat A.Ş.", Telefon = "04242000104", Eposta = "tedarik@anadolubakliyat.example", Adres = "Elazığ Toptancılar Sitesi" }
                ];
                db.Tedarikciler.AddRange(tedarikciler);
                db.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Başlangıç şube, kategori ve tedarikçi verileri hazırlanırken hata oluştu: {ex.InnerException?.Message ?? ex.Message}", ex);
        }
    }

    public List<Sube> SubeleriGetir()
    {
        using var db = new AkilliMarketDbContext();
        return db.Subeler.AsNoTracking().OrderBy(s => s.SubeId).ToList();
    }

    public List<Kategori> KategorileriGetir()
    {
        using var db = new AkilliMarketDbContext();
        return db.Kategoriler.AsNoTracking().OrderBy(k => k.KategoriId).ToList();
    }

    public List<Tedarikci> TedarikcileriGetir()
    {
        using var db = new AkilliMarketDbContext();
        return db.Tedarikciler.AsNoTracking().OrderBy(t => t.TedarikciId).ToList();
    }

    public List<Urun> UrunleriGetir()
    {
        using var db = new AkilliMarketDbContext();
        return db.Urunler
            .AsNoTracking()
            .Include(u => u.Kategori)
            .Include(u => u.Tedarikci)
            .OrderByDescending(u => u.UrunId)
            .ToList();
    }

    public List<StokOzetSatiri> StokListesiniGetir(int? subeId = null, bool sadeceKritik = false)
    {
        using var db = new AkilliMarketDbContext();

        var sorgu = db.SubeStoklari
            .AsNoTracking()
            .Include(ss => ss.Sube)
            .Include(ss => ss.Urun!)
                .ThenInclude(u => u.Kategori)
            .AsQueryable();

        if (subeId.HasValue && subeId.Value > 0)
            sorgu = sorgu.Where(ss => ss.SubeId == subeId.Value);

        List<StokOzetSatiri> liste = sorgu
            .Select(ss => new StokOzetSatiri
            {
                SubeStokId = ss.SubeStokId,
                SubeId = ss.SubeId,
                SubeAdi = ss.Sube != null ? ss.Sube.SubeAdi : string.Empty,
                UrunId = ss.UrunId,
                Barkod = ss.Urun != null ? ss.Urun.Barkod : string.Empty,
                UrunAdi = ss.Urun != null ? ss.Urun.UrunAdi : string.Empty,
                KategoriAdi = ss.Urun != null && ss.Urun.Kategori != null ? ss.Urun.Kategori.KategoriAdi : string.Empty,
                MevcutMiktar = ss.Miktar,
                KritikStokEsigi = ss.Urun != null ? ss.Urun.KritikStokEsigi : 0,
                BirimFiyat = ss.Urun != null ? ss.Urun.BirimFiyat : 0m
            })
            .OrderBy(x => x.SubeAdi)
            .ThenBy(x => x.UrunAdi)
            .ToList();

        if (sadeceKritik)
            liste = liste.Where(x => x.KritikMi).ToList();

        return liste;
    }

    public List<StokHareketi> HareketleriGetir(int? subeId = null)
    {
        using var db = new AkilliMarketDbContext();
        var sorgu = db.StokHareketleri
            .AsNoTracking()
            .Include(h => h.Sube)
            .Include(h => h.Urun)
            .AsQueryable();

        if (subeId.HasValue && subeId.Value > 0)
            sorgu = sorgu.Where(h => h.SubeId == subeId.Value);

        return sorgu.OrderByDescending(h => h.IslemTarihi).Take(100).ToList();
    }

    public void UrunEkle(Urun yeniUrun)
    {
        try
        {
            if (yeniUrun == null)
                throw new ArgumentNullException(nameof(yeniUrun), "Ürün bilgisi boş olamaz.");
            if (yeniUrun.KategoriId <= 0)
                throw new ArgumentException("Geçerli bir kategori seçmelisiniz.");
            if (yeniUrun.TedarikciId <= 0)
                throw new ArgumentException("Geçerli bir tedarikçi seçmelisiniz.");

            using var db = new AkilliMarketDbContext();
            if (db.Urunler.Any(u => u.Barkod == yeniUrun.Barkod))
                throw new InvalidOperationException($"'{yeniUrun.Barkod}' barkodlu ürün zaten kayıtlı.");

            db.Urunler.Add(yeniUrun);
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Veritabanına ürün eklenirken hata oluştu: {ex.InnerException?.Message ?? ex.Message}", ex);
        }
    }

    public void UrunGuncelle(Urun guncelUrun)
    {
        try
        {
            if (guncelUrun == null || guncelUrun.UrunId <= 0)
                throw new ArgumentException("Güncellenecek geçerli bir ürün seçilmelidir.");

            using var db = new AkilliMarketDbContext();
            Urun? mevcut = db.Urunler.FirstOrDefault(u => u.UrunId == guncelUrun.UrunId);
            if (mevcut == null)
                throw new KeyNotFoundException("Güncellenecek ürün veritabanında bulunamadı.");

            if (db.Urunler.Any(u => u.Barkod == guncelUrun.Barkod && u.UrunId != guncelUrun.UrunId))
                throw new InvalidOperationException($"'{guncelUrun.Barkod}' barkodu başka bir üründe kullanılıyor.");

            mevcut.Barkod = guncelUrun.Barkod;
            mevcut.UrunAdi = guncelUrun.UrunAdi;
            mevcut.KategoriId = guncelUrun.KategoriId;
            mevcut.TedarikciId = guncelUrun.TedarikciId;
            mevcut.BirimFiyat = guncelUrun.BirimFiyat;
            mevcut.KritikStokEsigi = guncelUrun.KritikStokEsigi;

            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Ürün güncellenirken veritabanı hatası oluştu: {ex.InnerException?.Message ?? ex.Message}", ex);
        }
    }

    public void UrunSil(int urunId)
    {
        try
        {
            if (urunId <= 0)
                throw new ArgumentException("Silinecek geçerli bir ürün seçilmelidir.");

            using var db = new AkilliMarketDbContext();
            Urun? urun = db.Urunler.FirstOrDefault(u => u.UrunId == urunId);
            if (urun == null)
                throw new KeyNotFoundException("Silinecek ürün bulunamadı.");

            if (db.SubeStoklari.Any(ss => ss.UrunId == urunId) || db.StokHareketleri.Any(h => h.UrunId == urunId))
                throw new InvalidOperationException("Bu ürüne ait şube stoğu veya stok hareketi bulunduğu için silinemez.");

            db.Urunler.Remove(urun);
            db.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Ürün silinirken veritabanı hatası oluştu: {ex.InnerException?.Message ?? ex.Message}", ex);
        }
    }

    public void StokHareketiKaydet(
        int subeId,
        int urunId,
        string hareketTipi,
        int miktar,
        decimal birimMaliyet,
        decimal? kilogramMiktar,
        string? aciklama)
    {
        try
        {
            if (subeId <= 0)
                throw new ArgumentException("Geçerli bir şube seçmelisiniz.");
            if (urunId <= 0)
                throw new ArgumentException("Geçerli bir ürün seçmelisiniz.");
            if (miktar <= 0)
                throw new ArgumentOutOfRangeException(nameof(miktar), "Hareket miktarı sıfırdan büyük olmalıdır.");
            if (birimMaliyet < 0)
                throw new ArgumentOutOfRangeException(nameof(birimMaliyet), "Birim maliyet negatif olamaz.");

            string normTip = hareketTipi?.Trim() ?? string.Empty;
            if (!_hareketKurallari.TryGetValue(normTip, out StokHareketKurali? kural))
                throw new ArgumentException("Geçersiz hareket tipi. Seçimler: Giris, Satis, Iade, Fire.");

            using var db = new AkilliMarketDbContext();
            Urun? urunKaydi = db.Urunler.Include(u => u.Kategori).FirstOrDefault(u => u.UrunId == urunId);
            if (urunKaydi == null)
                throw new KeyNotFoundException("Seçili ürün bulunamadı.");

            bool kiloGerekli = KategoriKiloGerektirirMi(urunKaydi.Kategori?.KategoriAdi);
            decimal? netKilo = null;

            if (kiloGerekli)
            {
                if (!kilogramMiktar.HasValue || kilogramMiktar.Value <= 0)
                    throw new ArgumentException($"'{urunKaydi.Kategori?.KategoriAdi}' kategorisindeki ürünler için geçerli bir Kilo (kg) değeri girmelisiniz.");
                netKilo = kilogramMiktar.Value;
            }

            using var transaction = db.Database.BeginTransaction();

            SubeStok? stokKaydi = db.SubeStoklari
                .FirstOrDefault(ss => ss.SubeId == subeId && ss.UrunId == urunId);

            int mevcutMiktar = stokKaydi?.Miktar ?? 0;
            int yeniMiktar = kural.StokDegisimiHesapla(mevcutMiktar, miktar);

            if (stokKaydi == null)
            {
                stokKaydi = new SubeStok
                {
                    SubeId = subeId,
                    UrunId = urunId,
                    Miktar = yeniMiktar,
                    SonGuncellemeTarihi = DateTime.Now
                };
                db.SubeStoklari.Add(stokKaydi);
            }
            else
            {
                stokKaydi.Miktar = yeniMiktar;
                stokKaydi.SonGuncellemeTarihi = DateTime.Now;
            }

            string? sonAciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim();
            if (netKilo.HasValue)
            {
                string kiloNotu = $"[{netKilo.Value:0.###} kg]";
                sonAciklama = string.IsNullOrWhiteSpace(sonAciklama) ? kiloNotu : $"{kiloNotu} {sonAciklama}";
            }

            var hareket = new StokHareketi
            {
                SubeId = subeId,
                UrunId = urunId,
                HareketTipi = normTip,
                Miktar = miktar,
                KilogramMiktar = netKilo,
                BirimMaliyet = birimMaliyet,
                IslemTarihi = DateTime.Now,
                Aciklama = sonAciklama
            };

            db.StokHareketleri.Add(hareket);
            db.SaveChanges();
            transaction.Commit();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException($"Stok hareketi kaydedilirken veritabanı hatası oluştu: {ex.InnerException?.Message ?? ex.Message}", ex);
        }
    }
}
