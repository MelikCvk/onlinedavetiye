# ÇevikPos Ürün Standartları — Tüm Uygulamalar İçin Ortak Kurallar

> **Nasıl kullanılır:** Yeni bir uygulama yaptırırken (yapay zekâ ya da yazılımcı) bu dosyayı ilk mesajda ver ve şunu yaz:
> *"Bu dosyadaki standartlara göre çalış. Teslimden önce Bölüm 10'daki kontrol listesini tek tek uygula ve sonucunu tablo hâlinde ver."*
> Böylece "şunu da kontrol et, bunu da unutma" diye tek tek yazmana gerek kalmaz.
>
> Bu dosya ÇevikPos ailesinde (ÇevikPos, QR Menü, İade Takip, Online Davetiye) yaşananlardan çıkarıldı ve **her yeni uygulama**
> (ör. Firma Radar) için geçerlidir. Örnekler davetiyeden verilmiş olabilir. Kural, uygulamanın kendi karşılığına uyarlanır
> (ör. "tasarım" → "rapor/ekran", "etkinlik bitişi" → "abonelik bitişi").

---

## 1. Ben ve çalışma şeklim

- Ürünleri **satmak** için yapıyorum. Her karar "müşteri bunu görünce alır mı?" sorusuyla verilir.
- Kısa, net, Türkçe cevap isterim: **ne yapıldı, sonuç ne, sıradaki adım ne.** Uzun liste ve gereksiz açıklama istemem.
- Bir şeyi sorduğumda dürüst cevap isterim. Hazır olmayan bir işe "hazır" denmez, test edilmemiş bir işe "çalışıyor" denmez.
- Görsel bir işe başlamadan önce **önce bana göster, onaylayınca yayına al.**
- Yayına almak benim onayımla olur. "Yayına al" dediğimde de tüm kontroller yapılmış olmalıdır.

## 2. Altın kurallar (pazarlıksız)

1. **Çalışan yapıyı bozma.** Yeni bir şey eklerken eski hiçbir şey bozulmaz. Sadece gerekli yerlere dokunulur, gereksiz silme/çıkarma yapılmaz.
2. **Test etmeden teslim yok.** Her değişiklik tek tek test edilir. Sonuçlar bana tablo hâlinde gelir.
3. **Eksiksiz ve hatasız.** Yarım iş, "sonra bakarız", kırık görsel, çalışmayan buton, kod hatası kabul edilmez.
4. **Bir yeri düzeltirken başka yeri bozma.** Değişiklikten sonra sitenin tamamı yeniden kontrol edilir.
5. **Bir özellik eklendiyse her yerde çalışır:** tüm tasarımlarda, tüm şablonlarda, yeni ve eski kayıtlarda, mobilde ve masaüstünde.
6. **Sır yok sohbette.** Şifre, FTP, API anahtarı sohbete yazılmaz. GitHub Secrets ya da güvenli form kullanılır.
7. **Dürüst satış.** Sahte "%20 indirim" (üstü çizili uydurma fiyat) yok. Bitmeyen "ilk 10 müşteri" vaadi yok. Kampanya varsa gerçek olur.

## 3. Tasarım standardı

- **Premium ve profesyonel.** "Bir yazılımcı özenerek yapmış" hissi vermeli: animasyon, müzik, geçişler, detay.
- **Pasif / sıradan tasarım yok.** Rakip örneklerinin seviyesi taban kabul edilir, onların üstüne çıkılır.
- **Her tasarım benzersiz.** Birbirine benzeyen tasarım, benzer kapak görseli, aynı fikrin tekrarı yok.
  Sitede zaten olan bir şeyi (ör. mühürlü zarf) tekrar etme. Daha önce yapılmamış fikirler getir.
- **Konuya uygun ciddiyet.** Düğün "oyuncak" gibi görünmez. Çocuk tasarımları eğlenceli olur, yetişkin tasarımları zarif.
- **Kategori kategori düşün:** her kategoride (düğün, nişan, kına, sünnet, doğum günü vb.) eşit ve yeterli sayıda güçlü tasarım olur.
- **Hız ve akış:**
  - İsimler ve önemli bilgi **geç gelmez**.
  - Açılış animasyonları **kısa** tutulur.
  - Açılışta takılma/donma olmaz.
- **Her ekrana sığar:** küçük telefon (iPhone SE), büyük telefon, tablet, masaüstü.
  Yazılar ve düğmeler üst üste binmez. Müzik düğmesi gibi sabit öğeler düğmelerin üstünü kapatmaz.
- **Site genelinde tek tasarım dili:** şifre sıfırlama, hata, bakım, giriş gibi yan sayfalar da ana sayfayla aynı görünür.
- **Görseller:**
  - Kapak fotoğrafları kesik olmaz (yüzler kırpılmaz).
  - Vitrinde boş/görselsiz kart olmaz.
  - Kapak görselleri birbirine benzemez.
- **Logo ve paylaşım:**
  - Telefona eklenince logo çıkar.
  - WhatsApp/sosyal medyada paylaşılınca doğru görsel ve başlık çıkar.
  - Ürün kendi adıyla görünür, altında "ÇevikPos tarafından geliştirildi" bilgisi yer alır.

## 3a. Marka tutarlılığı (tüm uygulamalarda aynı)

- **Logo tek yerden yönetilir:** panelden bir kez yüklenir ve **her yerde aynı** görünür:
  - site üst menüsü, alt bilgi
  - yönetim paneli ve müşteri paneli
  - giriş, şifre sıfırlama, hata sayfaları
  - **bakım / güncelleme ekranı**
  - tarayıcı simgesi (favicon) ve telefona ekleme simgesi
  - paylaşım görseli (WhatsApp/sosyal medya), e-posta, PDF/rapor çıktıları
- **Marka adı, renkler ve yazı tipi panelden değişir.** Değişiklik her ekrana yansır. Kodda gömülü eski logo/renk kalmaz.
- **Güncelleme/bakım ekranı** ürüne özgü olur: logo, ürün adı ve mesaj panelden düzenlenir, yayın sırasında otomatik görünür.
- Ürün kendi adıyla görünür, altında **"ÇevikPos tarafından geliştirildi"** imzası yer alır. Tüm ürünlerde aynı imza dili kullanılır.
- Teslimden önce logo tüm bu yerlerde tek tek kontrol edilir.

## 4. Yönetim paneli standardı

- **Her şey panelden düzenlenebilir (dinamik):** logo, yazılar, renkler, menü, bölümler, fiyatlar, SSS, iletişim, görseller. Koda sabit yazı gömülmez.
- **Mobilde rahat kullanılır.** Panel telefondan da hızlı iş görür.
- **Güvenlik ve kurtarma:**
  - Şifremi unuttum / şifre yenileme var.
  - Hatalı girişte kilitleme var.
  - Silinenler çöp kutusuna gider ve geri alınabilir.
- **Tek tıkla işler:** teslim mesajı, WhatsApp'a gönder, kopyala, "ödendi · yayınla" gibi.
- **Sıralama ve görünürlük panelden:** neyin önde, neyin gizli olacağını ben seçerim.
- **Müşteriye verilen panel/link** sade, güzel ve kontrol edilebilir olur (yanıtlar, liste, indirme). Müşteri giriş yapmadan güvenli bir linkle görür.
- Ödeme takibi panelde olur: ücret, ödenen, kalan.

## 5. Otomasyon ve iş akışı

- **Elle iş minimum.** Ben tek tek link/URL tanımlamam, sistem isimden otomatik üretir.
- **Şablon mantığı:** şablonu seçince sadece o şablonun alanları gelir. Müşteriden bilgi isteme mesajı hazır gelir.
- **Süre yönetimi:** etkinlik/abonelik bitince otomatik pasife alınır, kişisel veriler silinir. İstenirse aynı link yeniden kullanılır.
- **Self-servis öncelik:** müşteri ürünü kendisi seçer, bilgilerini girer, **canlı önizlemeyi** görür, öder ve link otomatik gelir.
  "Uğraşmak istemiyorum" diyen müşteri için her adımda **"bize ulaşın"** seçeneği bulunur.
- **Ödeme:** şirket kurulana kadar havale/EFT + panelden tek tıkla onay. Şirket kurulunca kartla ödeme eklenir, yapı baştan yazılmaz.
- **İletişim site içinde kalır:** "Bilgi al" başka siteye gitmez. WhatsApp ya da site içi form panelden seçilir, talepler panele düşer.

## 6. Satış ve vitrin

- **En iyiler önde.** Ziyaretçi ilk 5–10 ürüne bakıp karar verir. Sıralama iyiden kötüye gider, zayıflar pasife alınır.
- **Az ama güçlü.** Çok sayıda vasat ürün yerine az sayıda mükemmel ürün. Gereksizleri bana öner, birlikte karar verelim.
- **Paket yapısı açık:** Klasik / İmza / Premium. Müşteri hangi ürünün hangi pakette olduğunu kolayca anlar.
  Premium gerçekten premium olur: yeni, benzersiz, verdiği paranın karşılığı.
- **Fiyat panelden değişir.** Sayılar ("20 tasarım" gibi) otomatik hesaplanır, eskimiş sabit yazı kalmaz.
- **Demolar gerçekçi:** her ürünün tıklanınca açılan canlı örneği vardır ve gerçekten çalışır.
- Kategoriler sekmeli ve düzenli olur.

## 7. Google, marka, pazarlama

- **SEO baştan kurulur:**
  - robots.txt ve sitemap.xml
  - Başlık/açıklama, Open Graph, yapılandırılmış veri (JSON-LD)
  - Anahtar kelime sayfaları (ör. "online düğün davetiyesi")
  - Search Console doğrulaması panelden girilir
- **Kişisel veriler Google'a kapalıdır:** müşteri sayfaları noindex olur.
- **KVKK ve yasal sayfalar** hazır gelir (KVKK, gizlilik, çerez).
- **Bakım/güncelleme ekranı** ürüne özgü ve markalıdır.
- **Pazarlama paketi** (her ürün için):
  - Instagram reels videoları
  - Sesli anlatımlı tanıtım videoları (doğal ses; QR Menü'de kullanılan Microsoft kadın sesi)
  - Gönderi ve hikâye görselleri, açıklama metinleri, logo
  - Videolar kısa ve dikkat çekici olur, uzun animasyon beklemesi olmaz

## 8. Teknik altyapı

- **Kod GitHub'da.** `main`'e gönderince otomatik yayın olur. Yayın sadece değişen dosyaları yükler ve sonunda siteyi kontrol eder.
- **Canlı veri ayrı:** yayın müşteri verisine (App_Data gibi) asla dokunmaz.
- **Her gece otomatik, şifreli yedek** alınır ve elle "geri yükle" iş akışı bulunur.
- **Hız:** görseller küçültülür (webp, boyut boyut), site uykuya düşmesin diye sıcak tutulur.
- **Güvenlik:**
  - Form ve yüklemelerde sınırlar ve bot tuzağı
  - Dosya türü içerikten kontrol edilir
  - Güvenlik başlıkları
- **Belgeler repoda durur:** `README.md` (tanıtım), `CLAUDE.md` (çalışma kuralları), `docs/SISTEM-REHBERI.md` (A'dan Z'ye neyin nerede olduğu, arıza tablosu).
- **Test betikleri repoda durur.** Yeni oturum sıfırdan keşif yapmaz.
- GitHub ödeme/limit durumu takip edilir. Durursa yedek ve yayın da durur.

## 9. Takıldığımız yerler → çıkan kural

| Yaşanan sorun | Kural |
|---|---|
| Tasarımlar pasif ve sıradan kaldı, örneklerin gerisindeydi | Rakibin en iyisi taban kabul edilir. Önce görsel göster, onaydan sonra yayına al |
| "Premium" paket eski tasarımlardan seçildi | Premium = sıfırdan, yeni, benzersiz |
| Düğün tasarımları oyuncak gibi çıktı | Konuya uygun ciddiyet. Yetişkin işleri zarif olur |
| Tasarımlar ve kapaklar birbirine benzedi | Her yeni tasarım mevcutlarla karşılaştırılır. Tekrar yasak |
| Tasarımlar birbirine girdi, üst üste bindi | Her tasarım her ekranda tek tek ekran görüntüsüyle kontrol edilir |
| İsimler geç geliyordu, açılışta donma oldu | Önemli bilgi hemen görünür, animasyon kısa, performans ölçülür |
| Vitrinde "Sadece 8 tasarım" gibi eskimiş sabit yazı kaldı | Sayılar ve metinler otomatik ya da panelden gelir |
| "İzle" bazı telefonlarda açılmadı | Bağlantılar aynı sekmede açılır, gerçek tıklamayla test edilir |
| Bazı kartlar görselsiz kaldı, kapak fotoğrafı kesildi | Her kartın görseli olmalı. Kırpma yüzleri kesmemeli |
| Müzik düğmesi diğer düğmelerin üstüne bindi | Sabit öğeler çakışma testinden geçer (3 telefon boyutu) |
| Yan sayfalar (şifre sıfırlama vb.) ana siteden farklı görünüyordu | Site genelinde tek tasarım dili |
| Logo çıkmadı, paylaşınca yanlış görsel çıktı | Manifest, simge ve paylaşım görseli teslim listesinde |
| "Bilgi al" başka siteye gidiyordu, WhatsApp numarası yokken boşa düşüyordu | İletişim site içinde; numara yoksa form açılır |
| Yayın FTP zaman aşımı ve GitHub ödeme engeline takıldı | Yayın sonucu her zaman kontrol edilir. Başarısızsa "sunucuya dokunuldu mu" söylenir |
| Testler ve uzun sohbet çok token yedi | Özet çıktı okunur, tam test sadece yayın öncesi yapılır, konu değişince yeni oturum açılır |
| "Bitti mi, ne oldu" diye sormak zorunda kaldım | Uzun işlerde ara durum kısa kısa bildirilir |

## 10. Teslim öncesi kontrol listesi

Yayından önce hepsi tek tek yapılır ve sonuç tablo hâlinde verilir:

**Çalışırlık**
- [ ] Derleme hatasız ve uyarısız
- [ ] Tüm sayfalar açılıyor: 404 yok, 500 yok, JS hatası yok
- [ ] Tüm butonlar ve linkler gerçekten tıklanarak denendi
- [ ] Formlar: doğrulama, kaydetme, hata mesajları, tekrar gönderim
- [ ] Yeni özellik tüm tasarımlarda/şablonlarda ve eski kayıtlarda çalışıyor
- [ ] Özellik kapatılınca iz bırakmıyor, girilen veri korunuyor

**Görünüm**
- [ ] iPhone SE, büyük telefon, tablet, masaüstünde ekran görüntüsüyle kontrol edildi
- [ ] Üst üste binen yazı/düğme yok, sabit öğeler bir şeyi kapatmıyor
- [ ] Kırık ya da boş görsel yok, kapaklar düzgün kırpılmış ve birbirine benzemiyor
- [ ] Yan sayfalar ana siteyle aynı tasarım dilinde
- [ ] Logo panelden değişince her yerde değişiyor: site, panel, giriş/şifre sıfırlama, bakım/güncelleme ekranı, favicon, paylaşım görseli

**Panel**
- [ ] Tüm panel sayfaları açılıyor ve mobilde kullanışlı
- [ ] Yeni alanlar panelden düzenlenebiliyor, eski yazılar güncel
- [ ] İndirme/dışa aktarma (CSV, ZIP) çalışıyor
- [ ] Giriş, kilitleme, şifre yenileme çalışıyor

**Satış**
- [ ] Vitrin sırası: en iyiler önde, sayılar doğru
- [ ] Fiyatlar ve paket yazıları güncel ve dürüst
- [ ] Self-servis akışı uçtan uca denendi (seç → gir → önizle → öde → link)
- [ ] "Bize ulaşın" seçeneği çalışıyor

**Altyapı**
- [ ] Hız: ilk açılış hızlı, görseller küçültülmüş, takılma yok
- [ ] SEO dosyaları ve meta bilgiler yerinde, kişisel sayfalar noindex
- [ ] Yayın başarılı ve canlıda tekrar tarandı
- [ ] Yedek iş akışı çalışıyor
- [ ] Belgeler (README, CLAUDE.md, sistem rehberi) güncellendi

## 11. İletişim ve token kuralları

- Cevaplar kısa olur: ne yapıldı, sonuç ne, sıradaki adım ne.
- Uzun işlerde arada kısa durum bildirimi verilir. Beni "ne oldu" diye sormak zorunda bırakma.
- Test çıktılarının sadece özeti okunur, uzun loglar okunmaz.
- Her küçük değişiklikte sadece değişen yer test edilir. Tam test yayından önce bir kez yapılır.
- Konu değişince yeni oturum açılır. Proje notları repoda olduğu için yeni oturum hızlı başlar.

## 12. Yeni uygulamaya başlarken ilk mesaj (kopyala-yapıştır)

```
Yeni bir uygulama yapacağız: [ürün adı / ne işe yarar / hedef müşteri].
docs/URUN-STANDARTLARIM.md dosyasındaki tüm kurallara uy (dosya ekte; repoya da koy ve CLAUDE.md'de buna atıf yap).
1) Önce bana kısa bir plan ver: sayfalar, panel, veri yapısı, satış akışı, öncelik sırası.
2) Tasarımları yayına almadan önce görsel olarak göster.
3) Her teslimde Bölüm 10'daki kontrol listesini uygula ve sonucunu tablo hâlinde ver.
4) Repoya README.md, CLAUDE.md ve docs/SISTEM-REHBERI.md yaz, test betiklerini repoda tut.
Kısa yanıt ver, token tasarruflu çalış.
```
