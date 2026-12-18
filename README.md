# Akıllı Stok Takip (`AkilliMarketStokTakip`)

Elazığ ilçe şubeleri için geliştirilmiş, **C# Windows Forms (DevExpress)**, **Entity Framework Core** ve **SQL Server** tabanlı perakende zinciri stok yönetim uygulaması.

## Özellikler

- **5 Elazığ İlçe Şubesi:** Elazığ Merkez Şube, Kovancılar Şube, Karakoçan Şube, Palu Şube ve Sivrice Şube.
- **9 Kategori:** İçecek, Atıştırmalık, Temizlik, Pet, Kişisel Bakım, Manav, Ev Ürünleri, Bakliyat ve Pastane.
- **Kategoriye Duyarlı Kilo Desteği:** `Manav`, `Bakliyat` ve `Pastane` kategorilerinde kilo (`kg`) girişi aktifleşir; `İçecek` gibi adet bazlı kategorilerde kapalı kalır.
- **Ürün & Hareket Yönetimi:** Barkod tekilliği kontrolü, ürün ekleme/güncelleme/silme ve şube bazlı stok hareketleri (`Giris`, `Satis`, `Iade`, `Fire`).
- **Yapay Zeka Sipariş Asistanı:** Mevcut stok verilerine göre sipariş önerisi üretir; isteğe bağlı olarak `GEMINI_API_KEY` veya repoya girmeyen `appsettings.Local.json` içindeki `GeminiApiKey` ile canlı yanıt alır.

## Kurulum ve Çalıştırma

1. SSMS üzerinde `AkilliMarketDB` veritabanının hazır olduğundan emin olun.
2. Varsa mevcut `StokHareketleri` tablosuna şu sütunu ekleyin:
   ```sql
   USE AkilliMarketDB;
   GO
   IF COL_LENGTH('StokHareketleri', 'KilogramMiktar') IS NULL
       ALTER TABLE StokHareketleri ADD KilogramMiktar DECIMAL(18,3) NULL;
   GO
