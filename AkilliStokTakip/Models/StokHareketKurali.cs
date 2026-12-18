namespace AkilliStokTakip.Models;

public abstract class StokHareketKurali
{
    public abstract string HareketTipi { get; }
    public abstract int StokDegisimiHesapla(int mevcutMiktar, int hareketMiktari);
}

public sealed class GirisHareketKurali : StokHareketKurali
{
    public override string HareketTipi => "Giris";
    public override int StokDegisimiHesapla(int mevcutMiktar, int hareketMiktari) => mevcutMiktar + hareketMiktari;
}

public sealed class IadeHareketKurali : StokHareketKurali
{
    public override string HareketTipi => "Iade";
    public override int StokDegisimiHesapla(int mevcutMiktar, int hareketMiktari) => mevcutMiktar + hareketMiktari;
}

public sealed class SatisHareketKurali : StokHareketKurali
{
    public override string HareketTipi => "Satis";
    public override int StokDegisimiHesapla(int mevcutMiktar, int hareketMiktari)
    {
        if (mevcutMiktar < hareketMiktari)
            throw new InvalidOperationException($"Yetersiz stok! Mevcut: {mevcutMiktar}, İstenen satış: {hareketMiktari}");
        return mevcutMiktar - hareketMiktari;
    }
}

public sealed class FireHareketKurali : StokHareketKurali
{
    public override string HareketTipi => "Fire";
    public override int StokDegisimiHesapla(int mevcutMiktar, int hareketMiktari)
    {
        if (mevcutMiktar < hareketMiktari)
            throw new InvalidOperationException($"Yetersiz stok! Mevcut: {mevcutMiktar}, Fire miktarı: {hareketMiktari}");
        return mevcutMiktar - hareketMiktari;
    }
}