using Sentio.Sunucu.Alan;
using Sentio.Sunucu.Veri;

namespace Sentio.Sunucu;

// İstemcilerle paylaşılan veri sözleşmeleri. Web istemcisindeki web/src/api/turler.ts ile birebir eşleşir.

public sealed record OgretmenBilgisi(Guid Id, string KullaniciAdi, string AdSoyad, bool Yonetici, bool Deneme = false);

/// <summary>Sunucu herkese açık deneme hesabı veriyorsa sınırları.</summary>
public sealed record DenemeBilgisi(int SaklamaSaat, int DersDakika);

public sealed record HesapDurumu(bool KurulumGerekli, OgretmenBilgisi? Ogretmen, string Surum, DenemeBilgisi? Deneme = null);

public sealed record KurulumIstegi(string KullaniciAdi, string AdSoyad, string Parola);

public sealed record GirisIstegi(string KullaniciAdi, string Parola);

public sealed record ParolaDegistirmeIstegi(string Mevcut, string Yeni);

public sealed record OgretmenEklemeIstegi(string KullaniciAdi, string AdSoyad, string Parola, bool Yonetici);

public sealed record OturumOlusturmaIstegi(string Baslik, string? SinifAdi, OturumAyarlari? Ayarlar);

public sealed record OturumOzeti(
    Guid Id,
    string Baslik,
    string? SinifAdi,
    string KatilimKodu,
    OturumDurumu Durum,
    DateTime OlusturmaZamani,
    DateTime? BitisZamani,
    int KatilimciSayisi,
    int AktifSayisi,
    int UyariSayisi);

public sealed record OturumDetayi(
    Guid Id,
    string Baslik,
    string? SinifAdi,
    string KatilimKodu,
    OturumDurumu Durum,
    DateTime OlusturmaZamani,
    DateTime? BitisZamani,
    OturumAyarlari Ayarlar,
    string OgretmenAdi,
    bool SimulasyonCalisiyor);

public sealed record SimulasyonIstegi(int KisiSayisi);

// Öğrenci tarafı

public sealed record KatilimOnizleme(string Baslik, string? SinifAdi, string OgretmenAdi);

public sealed record KatilimIstegi(string Kod, string Ad);

public sealed record OgrenciAyarlari(int OrneklemeMs, bool OgrenciKendiniGorsun, bool DurtmeAcik);

public sealed record KatilimYaniti(
    Guid KatilimciId,
    string Jeton,
    Guid OturumId,
    string Baslik,
    string? SinifAdi,
    string OgretmenAdi,
    string Ad,
    OgrenciAyarlari Ayarlar);

/// <summary>Öğrenci istemcisinin her örnekleme aralığında gönderdiği ölçüm.</summary>
/// <param name="D">Duygu olasılıkları; <see cref="Duygu"/> sırasıyla 7 değer.</param>
/// <param name="Dikkat">0-1 arası dikkat tahmini (baş yönü ve bakış).</param>
/// <param name="Goz">0-1 arası göz açıklığı.</param>
/// <param name="Yuz">Karede yüz bulundu mu.</param>
public sealed record OkumaGirdisi(float[] D, float Dikkat, float Goz, bool Yuz);

public sealed record DurtmeBildirimi(string Tur, Duygu? Duygu, string? Metin, string Gonderen, DateTime Zaman);

// Galeri (ekran) analizi: öğretmen tarayıcısı izlediği yüzlerin ölçümlerini toplu gönderir.

public sealed record GaleriOkumasi(string IzKimligi, string Ad, OkumaGirdisi Okuma);

// Canlı yayın

public sealed record KatilimciAnligi(
    Guid Id,
    string Ad,
    KatilimciKaynagi Kaynak,
    string Durum,
    float[] Duygular,
    Duygu Baskin,
    float Dikkat,
    float Goz,
    bool Yuz,
    float Valans,
    float Katilim,
    float[] Iz,
    long? SonOkumaMs,
    Duygu? UyariDuygusu,
    int UyariSayisi,
    string? DisKimlik,
    SinyalTuru? Sinyal);

public sealed record SinifOzeti(
    int Toplam,
    int Aktif,
    float[] Dagilim,
    Duygu? Baskin,
    float Dikkat,
    float Valans,
    float Katilim,
    float OlumsuzOran);

public sealed record AnlikGoruntu(
    Guid OturumId,
    long ZamanMs,
    SinifOzeti Sinif,
    IReadOnlyList<KatilimciAnligi> Katilimcilar,
    EtkilesimDurumu Etkilesim);

// Etkileşim: öğrenci sinyalleri, hızlı yoklama, ders bölümleri ve mola

public sealed record SinyalBildirimi(long Id, Guid KatilimciId, string Ad, SinyalTuru Tur, string? Metin, long ZamanMs);

public sealed record YoklamaDurumu(Guid Id, YoklamaTuru Tur, string Soru, string[] Secenekler, int[] Sayilar, int Yanitlayan, long BaslangicMs);

public sealed record BolumDurumu(long Id, string Ad, bool Mola, long BaslangicMs, long? BitisMs, long? MolaBitisMs);

public sealed record EtkilesimDurumu(
    IReadOnlyList<SinyalBildirimi> Sorular,
    int Anlamadim,
    int Yavasla,
    YoklamaDurumu? Yoklama,
    BolumDurumu? Bolum,
    IReadOnlyList<BolumDurumu> Bolumler);

public sealed record YoklamaIstegi(YoklamaTuru Tur, string? Soru, string[]? Secenekler);

/// <summary>Öğrenciye giden yoklama; <paramref name="Secim"/> öğrenci daha önce yanıtladıysa doludur.</summary>
public sealed record YoklamaBildirimi(Guid Id, YoklamaTuru Tur, string Soru, string[] Secenekler, int? Secim);

public sealed record MolaBildirimi(long BitisMs);

/// <summary>Öğrenci bağlandığında ya da yeniden bağlandığında dersin o anki durumu.</summary>
public sealed record OgrenciDurumu(OgrenciAyarlari Ayarlar, YoklamaBildirimi? Yoklama, MolaBildirimi? Mola, SinyalTuru[] AcikSinyaller);

// Yönetim

public sealed record SunucuDurumu(
    string Surum,
    long CalismaSuresiSn,
    int CanliDers,
    int CevrimiciOgrenci,
    long VeritabaniBayt,
    int OgretmenSayisi,
    int DersSayisi,
    long OlcumSayisi);

public sealed record UyariBildirimi(
    long Id,
    Guid? KatilimciId,
    string? KatilimciAdi,
    UyariTuru Tur,
    Duygu? Duygu,
    string Mesaj,
    float? Oran,
    bool OgrenciyeIletildi,
    DateTime Zaman);

public sealed record IzlemeBaslangici(OturumDetayi Oturum, AnlikGoruntu Anlik, IReadOnlyList<UyariBildirimi> Uyarilar);

public sealed record SistemBilgisi(string Ad, string Surum, IReadOnlyList<string> Adresler, IReadOnlyList<IndirmeDosyasi> Indirmeler);

public sealed record IndirmeDosyasi(string Ad, long Boyut, string Adres);
