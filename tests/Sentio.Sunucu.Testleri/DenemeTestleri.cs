using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sentio.Sunucu.Canli;
using Sentio.Sunucu.Hizmetler;
using Sentio.Sunucu.Veri;

namespace Sentio.Sunucu.Testleri;

public sealed class DenemeFabrikasi : SentioFabrikasi
{
    protected override IEnumerable<(string Anahtar, string Deger)> EkAyarlar =>
    [
        ("Sentio:DenemeHesaplari", "true"),
        ("Sentio:DenemeUstSiniri", "3"),
    ];
}

/// <summary>Herkese açık deneme: ziyaretçiye geçici hesap, sınırlar ve süresi dolunca silme.</summary>
public class DenemeTestleri : IClassFixture<DenemeFabrikasi>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    private readonly DenemeFabrikasi _fabrika;

    public DenemeTestleri(DenemeFabrikasi fabrika) => _fabrika = fabrika;

    private HttpClient Istemci() => _fabrika.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });

    private async Task KurulumAsync()
    {
        var istemci = Istemci();
        var durum = await istemci.GetFromJsonAsync<HesapDurumu>("/api/hesap/durum", Json);
        if (durum!.KurulumGerekli)
        {
            (await istemci.PostAsJsonAsync("/api/hesap/kurulum", new KurulumIstegi("yonetici", "Okul Yöneticisi", "parola123"), Json)).EnsureSuccessStatusCode();
        }
    }

    private async Task TemizleAsync()
    {
        await using var kapsam = _fabrika.Services.CreateAsyncScope();
        var db = kapsam.ServiceProvider.GetRequiredService<SentioVeritabani>();
        await db.Ogretmenler.Where(o => o.Deneme).ExecuteDeleteAsync();
    }

    [Fact]
    public async Task Deneme_hesabi_ders_acar_parola_degistiremez_ve_yonetici_listesinde_gorunmez()
    {
        await KurulumAsync();
        await TemizleAsync();
        var ziyaretci = Istemci();

        var durum = await ziyaretci.GetFromJsonAsync<HesapDurumu>("/api/hesap/durum", Json);
        Assert.False(durum!.KurulumGerekli);
        Assert.Equal(new DenemeBilgisi(24, 60), durum.Deneme);

        var yanit = await ziyaretci.PostAsync("/api/hesap/deneme", null);
        yanit.EnsureSuccessStatusCode();
        var bilgi = (await yanit.Content.ReadFromJsonAsync<OgretmenBilgisi>(Json))!;
        Assert.True(bilgi.Deneme);
        Assert.False(bilgi.Yonetici);
        Assert.StartsWith("deneme-", bilgi.KullaniciAdi);

        var ders = await ziyaretci.PostAsJsonAsync("/api/oturumlar", new OturumOlusturmaIstegi("Deneme dersi", null, null), Json);
        ders.EnsureSuccessStatusCode();

        var parola = await ziyaretci.PostAsJsonAsync("/api/hesap/parola", new ParolaDegistirmeIstegi("x", "yeniparola1"), Json);
        Assert.Equal(HttpStatusCode.Forbidden, parola.StatusCode);

        var yonetici = Istemci();
        (await yonetici.PostAsJsonAsync("/api/hesap/giris", new GirisIstegi("yonetici", "parola123"), Json)).EnsureSuccessStatusCode();
        var liste = await yonetici.GetFromJsonAsync<OgretmenBilgisi[]>("/api/ogretmenler", Json);
        Assert.DoesNotContain(liste!, o => o.Deneme);
        // Deneme hesabı, gerçek bir hesap varken kurulumun yeniden açılmasına yol açmaz.
        Assert.Equal(HttpStatusCode.Conflict, (await Istemci().PostAsJsonAsync("/api/hesap/kurulum", new KurulumIstegi("baska", "Başka Biri", "parola123"), Json)).StatusCode);
    }

    [Fact]
    public async Task Ust_sinira_ulasilinca_yeni_deneme_hesabi_acilmaz()
    {
        await KurulumAsync();
        await TemizleAsync();
        for (var i = 0; i < 3; i++) (await Istemci().PostAsync("/api/hesap/deneme", null)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Istemci().PostAsync("/api/hesap/deneme", null)).StatusCode);
        await TemizleAsync();
    }

    [Fact]
    public async Task Uzun_ders_biter_suresi_dolan_hesap_verileriyle_silinir()
    {
        await KurulumAsync();
        await TemizleAsync();
        var ziyaretci = Istemci();
        (await ziyaretci.PostAsync("/api/hesap/deneme", null)).EnsureSuccessStatusCode();
        var ders = await ziyaretci.PostAsJsonAsync("/api/oturumlar", new OturumOlusturmaIstegi("Uzun ders", null, null), Json);
        var oturum = (await ders.Content.ReadFromJsonAsync<OturumDetayi>(Json))!;
        var depo = _fabrika.Services.GetRequiredService<CanliOturumDeposu>();
        var temizleyici = _fabrika.Services.GetRequiredService<DenemeTemizleyici>();

        // Ders, oluşturma zamanından 60 dakika sonra kendiliğinden biter; hesap durur.
        Assert.NotNull(depo.Bul(oturum.Id));
        _fabrika.Saat.Advance(TimeSpan.FromMinutes(61));
        await temizleyici.TemizleAsync();
        Assert.Null(depo.Bul(oturum.Id));
        Assert.Equal(HttpStatusCode.OK, (await ziyaretci.GetAsync($"/api/oturumlar/{oturum.Id}/rapor")).StatusCode);

        // 24 saat sonra hesap, dersleriyle birlikte silinir ve oturum çerezi geçersiz olur.
        _fabrika.Saat.Advance(TimeSpan.FromHours(24));
        await temizleyici.TemizleAsync();
        await using (var kapsam = _fabrika.Services.CreateAsyncScope())
        {
            var db = kapsam.ServiceProvider.GetRequiredService<SentioVeritabani>();
            Assert.False(await db.Oturumlar.AnyAsync(o => o.Id == oturum.Id));
            Assert.False(await db.Ogretmenler.AnyAsync(o => o.Deneme));
        }
        Assert.Equal(HttpStatusCode.Unauthorized, (await ziyaretci.GetAsync("/api/oturumlar")).StatusCode);
    }
}
