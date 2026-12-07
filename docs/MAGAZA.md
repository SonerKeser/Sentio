# Microsoft Store yayını

Sentio Masaüstü, Microsoft Store'a MSIX paketi olarak gönderilir. Paketi Store imzalar; kod imzalama sertifikası gerekmez. Store sürümünde kendini güncelleme kapalıdır, güncellemeleri Store dağıtır.

## Paket

- `surum.yml` iş akışı `magaza` platformuyla imzasız `Sentio-Masaustu-Magaza.appx` üretir. Paket sürüm dosyalarına yüklenmez, iş akışında **magaza-paketi** yapıtı olarak kalır.
- İş akışı paketin bir kopyasını geçici bir sertifikayla imzalar, kurar, açar ve kaldırır. Böylece yüklemeden önce paketin kurulabildiği ve açıldığı denenmiş olur.
- Paketin kimliği `masaustu/package.json` → `build.appx` alanlarındadır. `identityName`, `publisher` ve `publisherDisplayName` değerleri Partner Center'daki **Ürün kimliği** sayfasındakilerle birebir aynı olmalıdır.
- Store her gönderimde daha yüksek bir sürüm ister. `Directory.Build.props` ve `masaustu/package.json` sürümü yükseltilmeden yeni paket gönderilmez.

Yalnız Store paketini üretmek için:

```bash
gh workflow run surum.yml --ref vX.Y.Z -f etiket=vX.Y.Z -f platformlar=magaza
```

## Partner Center adımları

### 1. Ad ve kimlik

1. **Uygulamalar ve oyunlar → Yeni ürün → MSIX veya PWA uygulaması**. Ad: `Sentio`.
2. **Ürün yönetimi → Ürün kimliği** sayfasındaki üç değeri `masaustu/package.json` dosyasına yazın:
   - `Package/Identity/Name` → `identityName`
   - `Package/Identity/Publisher` → `publisher`
   - `Package/Properties/PublisherDisplayName` → `publisherDisplayName`
3. İş akışını `platformlar=magaza` ile çalıştırıp **magaza-paketi** yapıtını indirin.

### 2. Fiyat ve kullanılabilirlik

- **Fiyat:** Ücretsiz.
- **Görünürlük:** Herkese açık.
- **Pazarlar:** AB ve AEA dışındaki bütün pazarlar. AB Yapay Zekâ Yasası, eğitim kurumlarında duygu çıkaran sistemleri yasaklar ([Gizlilik › Mevzuat](GIZLILIK.md#mevzuat)).
  - Çıkarılacak AB ülkeleri (27): Almanya, Avusturya, Belçika, Bulgaristan, Çekya, Danimarka, Estonya, Finlandiya, Fransa, Hırvatistan, Hollanda, İrlanda, İspanya, İsveç, İtalya, Kıbrıs, Letonya, Litvanya, Lüksemburg, Macaristan, Malta, Polonya, Portekiz, Romanya, Slovakya, Slovenya, Yunanistan.
  - Çıkarılacak AEA ülkeleri: İzlanda, Lihtenştayn, Norveç.
  - Fransa'nın denizaşırı bölgeleri (Réunion, Martinik, Guadeloupe, Fransız Guyanası, Mayotte) ve Åland Adaları da AB'dedir. Listede ayrı görünüyorlarsa onları da çıkarın.

### 3. Özellikler

| Alan | Değer |
| --- | --- |
| Kategori | Eğitim |
| Gizlilik politikası | https://sonerkeser.github.io/Sentio/gizlilik.html |
| Web sitesi | https://sonerkeser.github.io/Sentio/ |
| Destek | https://github.com/SonerKeser/Sentio/issues |
| Donanım | Kamera (öğrenci için önerilir) |

### 4. Yaş derecelendirmesi

IARC anketini dürüstçe yanıtlayın:

- Uygulama oyun değildir.
- Kullanıcılar sınırlı biçimde iletişim kurar: öğretmen öğrenciye kısa mesaj gönderir, öğrenci söz isterken soru yazabilir.
- Öğrencinin yazdığı ad öğretmene iletilir.
- Konum paylaşılmaz, satın alma yoktur.

### 5. Paket

- **magaza-paketi** yapıtındaki `Sentio-Masaustu-Magaza.appx` dosyasını yükleyin.
- Paket kısıtlı `runFullTrust` yeteneğini kullanır. Gerekçe sorulursa: *Sentio, MSIX ile paketlenmiş Electron tabanlı bir Win32 masaüstü uygulamasıdır; masaüstü uygulaması olarak tam güvenle çalışması gerekir.*

### 6. Mağaza sayfası (Türkçe)

**Açıklama**

> Sentio, çevrim içi derslerde öğretmenin ekranın öbür ucundaki sınıfı hissetmesine yardım eder. Öğrencinin kamerası yalnızca kendi bilgisayarında çözümlenir; görüntü kaydedilmez ve hiçbir yere gönderilmez. Öğretmene saniyede bir yalnızca sayılar gider: yedi ifade sınıfının olasılığı, dikkat tahmini ve göz açıklığı.
>
> Öğretmen panelinde sınıfın havası, dikkat ve katılım canlı izlenir. Bir öğrencinin ifadesi belirlenen süre boyunca olumsuz kalırsa, dikkati dağılırsa ya da sınıfın büyük kısmı zorlanırsa uyarı düşer. Öğrenciler "Anlamadım", "Söz istiyorum" ve "Yavaşlar mısınız?" diyerek kendi seslerini de iletir. Ders bitince bölüm bölüm rapor ve dönem analitiği hazırdır.
>
> Sentio bir sunucuyla çalışır. Sunucuyu okulunuzun ya da kendi bilgisayarınıza ücretsiz kurabilir ya da hemen denemek için uygulamadaki "Deneme sunucusuna bağlanın" bağlantısını kullanabilirsiniz. Uygulama yerel ağda https olmadan da kamerayı açar, yerel ağdaki sunucuları kendiliğinden bulur ve ders sürerken arka planda çalışmayı sürdürür.
>
> Yüz ifadesi iç duygunun kesin göstergesi değildir. Sentio bir notlandırma ya da değerlendirme aracı değildir; öğrencinin açık rızasıyla, öğretmene yardımcı olmak için kullanılmalıdır.

**Özellikler**

- Görüntü cihazdan çıkmaz; sunucuya yalnızca sayılar gider
- Canlı sınıf paneli: ifade, dikkat ve katılım
- Kalıcı olumsuz ifade, dikkat dağınıklığı ve yorgunluk uyarıları
- Öğrencinin sesi: Anlamadım, söz isteme, yavaşlama isteği
- Hızlı yoklama: anlama, evet/hayır, çoktan seçmeli, puan
- Ders bölümleri, mola ve bölüm bölüm rapor
- Excel ve CSV dışa aktarma, dönem analitiği
- Galeri analizi: video konferans penceresinden çözümleme
- Yerel ağdaki sunucuyu kendiliğinden bulma
- Açık kaynak, kendi sunucunuzda çalışır

**Anahtar sözcükler:** sınıf, çevrim içi ders, öğretmen, dikkat, yoklama, uzaktan eğitim, eğitim

**Ekran görüntüleri** (`docs/magaza/`, 1600×960 PNG):

| Dosya | Başlık |
| --- | --- |
| `1-panel.png` | Canlı sınıf paneli: sınıfın havası, öğrenciler ve sınıfın sesi |
| `2-rapor.png` | Ders raporu: ifade akışı, dikkat ve öne çıkan anlar |
| `3-rapor-bolumler.png` | Bölüm bölüm değerlendirme ve yoklama sonuçları |
| `4-analitik.png` | Dönem analitiği: dersler boyunca katılım ve anlama |

**Telif ve lisans:** © 2026 Soner Keser. MIT lisansı: https://github.com/SonerKeser/Sentio/blob/main/LICENSE

### 7. Sertifika notları

Denetçiler için (İngilizce):

> Sentio is the desktop client of a self-hosted classroom server. The user interface is in Turkish. To test without your own server:
>
> 1. Start the app, select "Ders yöneteceğim" (teacher) and click "Deneme sunucusuna bağlanın" (connects to https://sentio.vowtech.com.tr).
> 2. On the sign-in screen click "Deneme hesabıyla gir". A temporary teacher account is created; no password is needed.
> 3. Click "Yeni ders başlat", type any title and click "Dersi başlat".
> 4. Click "Sanal sınıf", then "16 öğrenciyle başlat" to simulate students.
> 5. To test the student side, run the app on a second device, select "Derse katılacağım", connect to the same server, enter the six-character lesson code shown in the teacher panel and allow the camera.
>
> Camera frames are processed on the device and never leave it; only numeric estimates are sent to the server. The microphone is never used. runFullTrust is required because this is an Electron-based Win32 desktop application packaged as MSIX.
