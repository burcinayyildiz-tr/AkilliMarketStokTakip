using System.Text.Json;

namespace AkilliStokTakip.Data;

public static class BaglantiYardimcisi
{
    private const string VarsayilanBaglanti =
        "Server=.\\SQLEXPRESS;Database=AkilliMarketDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string BaglantiDizesiniGetir()
    {
        string? envBaglanti = Environment.GetEnvironmentVariable("AKILLIMARKET_DB_CONNECTION");
        if (!string.IsNullOrWhiteSpace(envBaglanti))
            return envBaglanti.Trim();

        string[] adayDosyalar =
        [
            Path.Combine(AppContext.BaseDirectory, "appsettings.Local.json"),
            Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Local.json"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\appsettings.Local.json"))
        ];

        foreach (string dosyaYolu in adayDosyalar)
        {
            if (!File.Exists(dosyaYolu))
                continue;

            try
            {
                string json = File.ReadAllText(dosyaYolu);
                using JsonDocument doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connSection) &&
                    connSection.TryGetProperty("AkilliMarketDb", out JsonElement connValue))
                {
                    string? deger = connValue.GetString();
                    if (!string.IsNullOrWhiteSpace(deger))
                        return deger.Trim();
                }
            }
            catch
            {
                // Sonraki adaya geç
            }
        }

        return VarsayilanBaglanti;
    }
}