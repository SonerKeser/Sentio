# Gizlilik, etik ve mevzuat

Sentio, öğrencilerin yüz ifadesini çözümleyen bir sistemdir. Bu, dikkatle ele alınması gereken bir iştir. Bu belge sistemin tasarımdaki güvencelerini ve kurumların kullanmadan önce yapması gerekenleri özetler. Hukuki danışmanlık yerine geçmez.

Uygulamanın kullanıcılara yönelik gizlilik politikası: [sonerkeser.github.io/Sentio/gizlilik.html](https://sonerkeser.github.io/Sentio/gizlilik.html). Aynı sayfa her Sentio sunucusunda `/gizlilik.html` adresinde de açılır.

## Tasarımdaki güvenceler

| Güvence | Nasıl |
| --- | --- |
| Görüntü cihazdan çıkmaz | Kamera kareleri yalnızca öğrencinin tarayıcısında işlenir; kaydedilmez, gönderilmez. Sunucuya yalnızca sayılar gider. |
| Yüz tanıma yok | Öğrenci kimliği katılım koduyla verdiği addan gelir. Galeri analizinde yüz tanımlayıcıları yalnızca öğretmenin tarayıcı belleğinde, sayfa açıkken tutulur; sunucuya ya da diske yazılmaz. |
| Açık rıza | Öğrenci, ne işlendiğini anlatan ekranı onaylamadan katılım kaydı bile oluşmaz. |
| Kontrol öğrencide | "Duraklat" kamerayı kapatır ve ölçüm göndermeyi durdurur; öğretmen yalnızca "duraklattı" bilgisini görür. |
| Silme hakkı | Öğrenci dersten ayrılırken "Bu dersteki verilerimi sil" seçeneğiyle ölçümlerini, yoklama yanıtlarını, beyanlarını ve kendisiyle ilgili uyarıları kalıcı olarak sildirebilir; raporda adı görünmez. |
| Kişisel özet cihazda | Ders sonunda öğrenciye gösterilen özet yalnızca onun cihazında hesaplanır ve gönderilmez. |
| Mola | Mola boyunca kameralar kapanır, hiçbir ölçüm işlenmez. |
| Veri en aza indirme | Saklanan: ad, katılım zamanı, saniyelik 7 olasılık + dikkat + göz açıklığı + yüz var/yok, uyarılar. |
| Anonim mod | Panelde ve raporlarda adlar yerine sıra numaraları. |
| Saklama süresi | Biten dersler varsayılan 180 gün sonra kendiliğinden silinir; öğretmen bir dersi istediği an silebilir. Yedek dosyaları da kişisel veri içerir; güvenli saklayın. Deneme hesapları bütün verileriyle 24 saat sonra silinir. |
| Yerinde barındırma | Veriler yalnızca kurumun kendi sunucusundadır; üçüncü taraf hizmet ya da analiz yoktur. |

## Bilimsel sınırlar

- Yüz ifadesi iç duygu durumunun güvenilir bir göstergesi değildir. Aynı his farklı kişilerde, kültürlerde ve bağlamlarda farklı ifade edilir.
- Model ışık, açı, gözlük, maske ve kamera kalitesinden etkilenir; bazı gruplarda daha yüksek hata oranı gösterebilir.
- Bu nedenle Sentio "üzgün" demez, "üzgün görünüyor" der; tekil kareler yerine kalıcı eğilimlere bakar ve uyarıları destek amaçlı tutar.

**Sentio bir değerlendirme, notlandırma ya da disiplin aracı değildir ve böyle kullanılmamalıdır.**

## Mevzuat

### Türkiye: KVKK

- Yüz görüntüsünden çıkarım yapılması kişisel veri işlemedir; reşit olmayan öğrenciler söz konusuysa veli onayı gerekir.
- Kurum **veri sorumlusu** olarak aydınlatma yükümlülüğünü yerine getirmeli ve **açık rıza** almalıdır. Uygulamadaki rıza ekranı bunun yerine geçmez, bir parçasıdır.
- Sunucuyu kurum içinde barındırmak yurt dışına aktarım sorununu ortadan kaldırır.

### Avrupa Birliği: Yapay Zekâ Yasası

AB Yapay Zekâ Yasası'nın (Tüzük 2024/1689) 5(1)(f) maddesi, 2 Şubat 2025'ten bu yana **işyerlerinde ve eğitim kurumlarında** kişilerin duygularını çıkaran yapay zekâ sistemlerinin kullanımını, tıbbi ya da güvenlik gerekçeleri dışında **yasaklar**. Sentio'yu AB'deki eğitim kurumlarında kullanmayın.

### Araştırma kullanımı

Akademik çalışmalarda etik kurul onayı alın; katılımcı bilgilendirme formunda yukarıdaki sınırları açıkça belirtin; ham veriyi (CSV) anonimleştirerek analiz edin.

## Örnek aydınlatma metni

> Bu derste, isteğe bağlı olarak Sentio uygulaması kullanılmaktadır. Uygulama, kameranızdan alınan görüntüyü yalnızca kendi cihazınızda işleyerek yüzünüzdeki görünür ifadeyi yedi sınıfta tahmin eder ve ekrana bakma durumunuzu değerlendirir. Görüntünüz kaydedilmez ve hiçbir yere gönderilmez. Öğretmeninize ve okul sunucusuna yalnızca bu tahminlerin sayısal değerleri gider. Amaç, dersin akışını iyileştirmektir; veriler not verme ya da değerlendirme için kullanılmaz. Analizi istediğiniz an duraklatabilir ya da dersten ayrılabilirsiniz. Veriler [N] gün sonra silinir. Sorularınız için: [iletişim].
