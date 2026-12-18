using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace AkilliStokTakip.Services;

public class StokYapayZekaServisi
{
    private static readonly HttpClient HttpClientNesnesi = new()
    {
        Timeout = TimeSpan.FromSeconds(25)
    };

    private static string? ApiAnahtariniGetir()
    {
        string? envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        if (!string.IsNullOrWhiteSpace(envKey))
            return envKey.Trim();

        string[] adayDosyalar =
        [
            Path.Combine(AppContext.BaseDirectory, "appsettings.Local.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Local.json"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\appsettings.Local.json"))
        ];

        foreach (string dosya in adayDosyalar)
        {
            if (!File.Exists(dosya))
                continue;

            try
            {
                string json = File.ReadAllText(dosya);
                using JsonDocument doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("GeminiApiKey", out JsonElement keyElem))
                {
                    string? val = keyElem.GetString();
                    if (!string.IsNullOrWhiteSpace(val))
                        return val.Trim();
                }
            }
            catch
            {
                // Sonraki adaya geç
            }
        }

        return null;
    }

    public async Task<string> StokOneriUretAsync(List<StokOzetSatiri> stoklar, string? ekSoru = null)
    {
        if (stoklar == null || stoklar.Count == 0)
            return "Şu anda analiz edilecek stok kaydı bulunmuyor. Önce şube ve ürün/stok girişi yapabilirsiniz.";

        string? apiKey = ApiAnahtariniGetir();
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return YerelOneriOlustur(stoklar) +
                   "\n\nBilgi: Canlı yapay zeka yanıtı almak için repoya girmeyen appsettings.Local.json dosyasına 'GeminiApiKey' eklemeniz gerekir. Anahtar tanımlanmadığı için stok verilerine dayalı otomatik sipariş hesabı gösterildi.";
        }

        try
        {
            var ozetMetinBuilder = new StringBuilder();
            ozetMetinBuilder.AppendLine("Sen bir perakende zinciri stok yönetim asistanısın. Aşağıdaki stok verilerine göre kısa, maddeli ve uygulanabilir Türkçe sipariş ve reyon aksiyon önerileri üret:");
            if (!string.IsNullOrWhiteSpace(ekSoru))
                ozetMetinBuilder.AppendLine($"Kullanıcı sorusu/odak noktası: {ekSoru.Trim()}");

            foreach (StokOzetSatiri satir in stoklar.Take(40))
            {
                ozetMetinBuilder.AppendLine(
                    $"- Şube: {satir.SubeAdi} | Ürün: {satir.UrunAdi} ({satir.Barkod}) | Kategori: {satir.KategoriAdi} | Mevcut: {satir.MevcutMiktar} | Kritik Eşik: {satir.KritikStokEsigi} | Durum: {satir.StokDurumu}");
            }

            string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={Uri.EscapeDataString(apiKey)}";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = ozetMetinBuilder.ToString() }
                        }
                    }
                }
            };

            string jsonBody = JsonSerializer.Serialize(payload);
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            using HttpResponseMessage response = await HttpClientNesnesi.PostAsync(endpoint, content);

            string responseText = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return $"Gemini API yanıtı alınamadı (HTTP {(int)response.StatusCode}). Otomatik stok önerisi aşağıdadır:\n\n" +
                       YerelOneriOlustur(stoklar);
            }

            using JsonDocument doc = JsonDocument.Parse(responseText);
            if (doc.RootElement.TryGetProperty("candidates", out JsonElement candidates) &&
                candidates.GetArrayLength() > 0 &&
                candidates[0].TryGetProperty("content", out JsonElement contentObj) &&
                contentObj.TryGetProperty("parts", out JsonElement parts) &&
                parts.GetArrayLength() > 0 &&
                parts[0].TryGetProperty("text", out JsonElement textElem))
            {
                string? yanit = textElem.GetString();
                if (!string.IsNullOrWhiteSpace(yanit))
                    return yanit.Trim();
            }

            return YerelOneriOlustur(stoklar);
        }
        catch (Exception ex)
        {
            return $"Yapay zeka isteği sırasında hata oluştu: {ex.Message}\n\n" +
                   YerelOneriOlustur(stoklar);
        }
    }

    private static string YerelOneriOlustur(List<StokOzetSatiri> stoklar)
    {
        List<StokOzetSatiri> kritikUrunler = stoklar.Where(s => s.KritikMi).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("=== Stok Durum Analizi ve Sipariş Önerileri ===");
        sb.AppendLine($"İncelenen stok satırı: {stoklar.Count} | Kritik seviyedeki satır: {kritikUrunler.Count}");

        if (kritikUrunler.Count == 0)
        {
            sb.AppendLine("- Tüm ürünlerde mevcut stok kritik eşiğin üzerinde; acil sipariş ihtiyacı görünmüyor.");
            return sb.ToString();
        }

        foreach (StokOzetSatiri item in kritikUrunler)
        {
            int hedefStok = Math.Max(item.KritikStokEsigi * 2, item.KritikStokEsigi + 10);
            int onerilenSiparis = Math.Max(1, hedefStok - item.MevcutMiktar);
            sb.AppendLine($"- [{item.SubeAdi}] {item.UrunAdi}: Mevcut {item.MevcutMiktar}, Kritik Eşik {item.KritikStokEsigi} -> Önerilen sipariş: {onerilenSiparis} adet.");
        }

        return sb.ToString();
    }
}