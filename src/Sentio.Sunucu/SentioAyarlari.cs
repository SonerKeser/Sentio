namespace Sentio.Sunucu;

public sealed class SentioAyarlari
{
    public const string Bolum = "Sentio";

    /// <summary>SQLite veritabanının bulunduğu klasör. Göreli yol uygulama klasörüne göre çözülür.</summary>
    public string VeriKlasoru { get; set; } = "veri";

    /// <summary>Biten oturumların saklanacağı gün sayısı. 0 ya da eksi değer otomatik silmeyi kapatır.</summary>
    public int VeriSaklamaGun { get; set; } = 180;

    /// <summary>Öğrencilere gösterilecek adres (ör. https://sentio.okul.edu.tr). Boşsa yerel ağ adresleri listelenir.</summary>
    public string? GenelAdres { get; set; }

    /// <summary>Çevrimdışı kurulumlar için istemci kurulum dosyalarının konduğu klasör.</summary>
    public string IndirmeKlasoru { get; set; } = "indirmeler";

    /// <summary>Sunucuyu yerel ağa UDP 5758 üzerinden duyurur; masaüstü uygulaması bulunan sunucuları listeler.</summary>
    public bool AgDuyurusu { get; set; } = true;

    /// <summary>Windows'ta konsoldan çalıştırıldığında paneli varsayılan tarayıcıda açar.</summary>
    public bool AcilistaTarayiciAc { get; set; }

    /// <summary>Herkese açık deneme: giriş ekranındaki düğme her ziyaretçiye geçici bir öğretmen hesabı açar.</summary>
    public bool DenemeHesaplari { get; set; }

    /// <summary>Deneme hesabının bütün verileriyle silinmesine kadar geçen süre (saat).</summary>
    public int DenemeSaklamaSaat { get; set; } = 24;

    /// <summary>Deneme hesabındaki canlı dersin kendiliğinden bittiği süre (dakika).</summary>
    public int DenemeDersDakika { get; set; } = 60;

    /// <summary>Aynı anda var olabilecek en çok deneme hesabı.</summary>
    public int DenemeUstSiniri { get; set; } = 100;
}
