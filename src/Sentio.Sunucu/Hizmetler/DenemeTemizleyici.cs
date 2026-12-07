using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Sentio.Sunucu.Canli;
using Sentio.Sunucu.Veri;

namespace Sentio.Sunucu.Hizmetler;

/// <summary>
/// Herkese açık denemede deneme hesaplarının uzun süren canlı derslerini bitirir, süresi dolan hesapları
/// dersleri ve bütün ölçümleriyle birlikte siler. Yalnız <see cref="SentioAyarlari.DenemeHesaplari"/> açıkken çalışır.
/// </summary>
public sealed class DenemeTemizleyici(
    IDbContextFactory<SentioVeritabani> fabrika,
    CanliOturumDeposu depo,
    OturumYoneticisi yonetici,
    IOptions<SentioAyarlari> ayarlar,
    TimeProvider saat,
    ILogger<DenemeTemizleyici> gunluk) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken iptal)
    {
        if (!ayarlar.Value.DenemeHesaplari) return;
        using var zamanlayici = new PeriodicTimer(TimeSpan.FromMinutes(5));
        do
        {
            try
            {
                await TemizleAsync(iptal);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                gunluk.LogError(ex, "Deneme hesapları temizlenemedi.");
            }
        } while (await zamanlayici.WaitForNextTickAsync(iptal));
    }

    public async Task TemizleAsync(CancellationToken iptal = default)
    {
        var a = ayarlar.Value;
        var simdi = saat.GetUtcNow().UtcDateTime;
        var hesapSiniri = simdi.AddHours(-a.DenemeSaklamaSaat);
        var dersSiniri = simdi.AddMinutes(-a.DenemeDersDakika);

        await using var db = await fabrika.CreateDbContextAsync(iptal);
        var hesaplar = await db.Ogretmenler.Where(o => o.Deneme)
            .Select(o => new { o.Id, o.OlusturmaZamani })
            .ToDictionaryAsync(o => o.Id, o => o.OlusturmaZamani, iptal);
        if (hesaplar.Count == 0) return;
        var suresiDolan = hesaplar.Where(h => h.Value < hesapSiniri).Select(h => h.Key).ToList();

        foreach (var canli in depo.Hepsi.Where(o => hesaplar.ContainsKey(o.OgretmenId)).ToList())
        {
            if (canli.OlusturmaZamani < dersSiniri || suresiDolan.Contains(canli.OgretmenId)) await yonetici.BitirAsync(canli.Id);
        }

        if (suresiDolan.Count == 0) return;
        var silinen = await db.Ogretmenler.Where(o => suresiDolan.Contains(o.Id)).ExecuteDeleteAsync(iptal);
        gunluk.LogInformation("Süresi dolan {Adet} deneme hesabı verileriyle silindi.", silinen);
    }
}
