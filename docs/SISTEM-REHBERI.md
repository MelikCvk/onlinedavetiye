# Online Davetiye — A'dan Z'ye Sistem Rehberi

Bu belge "neyin nerede olduğunu" gösterir. Bir sorun gördüğünde önce **1. Hızlı arıza tablosu**na bak,
sonra ilgili bölüme git. Dosya yolları repo köküne göredir.

> Sitenin kısa tanıtımı ve kurulum adımları `README.md`'de, çalışma kuralları `CLAUDE.md`'dedir.

---

## İçindekiler
1. [Hızlı arıza tablosu](#1-hızlı-arıza-tablosu)
2. [Genel yapı](#2-genel-yapı)
3. [Herkese açık adresler](#3-herkese-açık-adresler)
4. [Yönetim paneli: sayfa sayfa](#4-yönetim-paneli-sayfa-sayfa)
5. [Veri "tabloları" (App_Data)](#5-veri-tabloları-app_data)
6. [Davetiye alanları (tam liste)](#6-davetiye-alanları-tam-liste)
7. [Diğer kayıtlar: yanıt, talep, şablon, sayfa, site içeriği](#7-diğer-kayıtlar)
8. [Tasarımlar: paketler, düzenler, dosyalar](#8-tasarımlar-paketler-düzenler-dosyalar)
9. [Servisler (arka plan kodu)](#9-servisler-arka-plan-kodu)
10. [Otomatik işler ve sınırlar](#10-otomatik-işler-ve-sınırlar)
11. [Sürüm / bayrak dosyaları](#11-sürüm--bayrak-dosyaları)
12. [Yayın, yedek, geri yükleme](#12-yayın-yedek-geri-yükleme)
13. [Test betikleri](#13-test-betikleri)
14. [Yeni bir şey eklerken kontrol listesi](#14-yeni-bir-şey-eklerken-kontrol-listesi)
15. [Self-servis sipariş (müşteri kendisi yapar)](#15-self-servis-sipariş)
16. [Vitrin sırası](#16-vitrin-sırası)
17. [İndirim kodları](#17-indirim-kodları)
18. [SEO: tasarım sayfaları](#18-seo-tasarım-sayfaları)
19. [SEO: davetiye sözleri](#19-seo-davetiye-sözleri)

---

## 1. Hızlı arıza tablosu

| Belirti | İlk bakılacak yer |
|---|---|
| Site hiç açılmıyor / 500 hatası | GitHub Actions → "Online Davetiye yayını" son çalışma; sunucuda `App_Data` yazma izni; `deploy/app_offline.htm` kalmış mı |
| Yayın "job was not started … payments" | GitHub → Settings → Billing (ödeme/harcama limiti). Sunucuya dokunulmamıştır |
| Yayın FTP "connect timeout" | Sunucuya dokunulmamıştır; Actions'ta **Re-run** |
| Ana sayfada yazı yanlış | Panel → **Site içeriği** (`App_Data/site.json`). Sabit kalan yazılar: `Pages/Index.cshtml`, `Pages/Shared/_Vitrin*.cshtml` |
| Ana sayfada kart görseli boş | `wwwroot/demo/k/kart-{stil}.*` var mı; kodu `Pages/Index.cshtml` → `KartYedek()` / `KartGorseli()` |
| "İzle" / örnek açılmıyor | `/ornek-{stil}` adresi; demo verisi `Services/Yardimcilar.cs` (örnek davetiyeler), `Yardimcilar.Surum` |
| Davetiye açılmıyor ("bulunamadı") | `App_Data/davetiyeler/{id}.json` içinde `Kod` ve `Yayinda`; pasif mi (`Pasif`) |
| "Süresi doldu" görünüyor | Etkinlikten 14 gün sonra otomatik pasif (`Services/Temizlik.cs`, `Davetiye.BitisZamani`). Panel → Duzenle → "Linki yeniden kullan" |
| Davetiyede tasarım bozuk | Stilin düzen grubunu bul (Bölüm 8) → ilgili `.cshtml` + `wwwroot/assets/davetiye-*.css/js` |
| Müzik çalmıyor | Davetiyede `MuzikYolu`; dosya `App_Data/yuklenen` ya da `wwwroot/muzik`; kütüphane `App_Data/kutuphane` |
| Müzik düğmesi bir düğmenin üstünde | `wwwroot/assets/davetiye.js` sondaki "Müzik düğmesi … boş köşeye geçer" bölümü; CSS `.muzik-dugme.md-ust/.md-sol` |
| LCV (katılım) gönderilmiyor | `Pages/Davetiye.cshtml.cs` → `OnPostLcv`; IP sınırı saatte 15 (`Services/LcvSiniri.cs`); `LcvAcik`, `LcvSonTarih`, `AzamiKisi` |
| Yanıtlar listede yok | `App_Data/yanitlar/{id}.json`; panel → Yanıtlar (`/yonetim/yanitlar?id=…`) |
| Müşteri linki (liste) açılmıyor | `/{kod}/liste?a=ANAHTAR`; anahtar `SahipAnahtari`. Panel → Duzenle → "Yeni anahtar" eski linki kapatır |
| Anı albümü yüklemiyor | `AlbumAcik`; sınırlar: tek seferde 20, davetiye başına 300, IP başına saatte 60 (`AlbumSiniri`) |
| Ek etkinlik (kına/nikâh) kartı çıkmıyor | `EkEtkinlikAcik` işaretli **ve** `EkEtkinlikTarih` dolu olmalı (`EkEtkinlikVar`) |
| "Yazı değiştir" çalışmıyor | Satır biçimi `Eski = Yeni`; kod `Pages/Shared/_DavetiyeIcerik.cshtml` içindeki satır içi betik; ayrıştırma `Yardimcilar` → `YaziCiftleri` |
| Panel girişi kilitlendi | 5 hatalı deneme → o IP 15 dk kilit. Şifre unutulduysa `/yonetim/sifre-yenile` (kod `App_Data/sifre-yenileme-kodu.txt`) |
| Talep (bilgi al formu) düşmüyor | `Pages/BilgiAl.cshtml.cs`; `App_Data/talepler.json`; IP başına 10 dk'da 5 talep; Site içeriği → İletişim yöntemi |
| Paket sayısı / fiyat yanlış | Panel → Site içeriği → Paketler; tasarımın paketi: Panel → **Tasarım paketleri** (`App_Data/tasarim-paketleri.json`) |
| Google'da görünmüyor | `/robots.txt`, `/sitemap.xml` (`Services/Vitrin.cs` → `Seo`, `Program.cs`); Site içeriği → Google doğrulama kodu |
| Bir tasarım sayfası (`/tasarim/...`) 404 | Demo yayında değil / pasif / vitrinde gizli ya da Site içeriği → Kategoriler'de kodu yok. `Services/TasarimKatalogu.cs` |
| Sitede "Kendin oluştur" görünmüyor | Panel → **Ödeme ve sipariş**: self-servis açık **ve** en az bir IBAN girili olmalı (`App_Data/odeme.json`) |
| Müşteri sipariş verdi, panelde nerede | Panel → Davetiyeler: sipariş satırı, "Ödendi · yayınla" (`Yonetim/Index` → `OnPostOdendi`) |
| Sipariş sayfası fiyat göstermiyor | Site içeriği → Paketler'de fiyat yazılı mı (`SelfServis` fiyatı oradan okur) |
| Canlı önizleme boş | `Pages/Olustur.cshtml.cs` → `OnPostOnizle`; `wwwroot/assets/olustur.js` |
| Sipariş kayboldu | Ödenmeyen ve "ödedim" denmeyen siparişler 7 gün sonra silinir (`DavetiyeDeposu`) |
| Vitrinde tasarım sırası / gizli tasarım | Panel → **Tasarım paketleri** (sıra no, öne çıkar, gizle) → `App_Data/vitrin-sirasi.json` |
| İndirim şeridi görünmüyor | Panel → **İndirim kodları**: kod aktif, "Sitede duyur" seçili, süresi/hakkı dolmamış **ve** siteden sipariş açık olmalı |
| İndirim kodu kabul edilmiyor | Kod durdurulmuş / süresi dolmuş / hakkı bitmiş / başka pakete ait (müşteriye nedeni yazılır). `Services/Kupon.cs` → `KuponKurali.Hata` |
| Bakım sayfası görünüyor | `App_Data/bakim.htm` / Panel → **Marka** (`Services/BakimSayfasi.cs`) |

---

## 2. Genel yapı

- **Teknoloji:** ASP.NET Core 10, Razor Pages. Veritabanı **yok**; tüm veri `App_Data/` altındaki JSON dosyalarında.
- **Sunucu:** Plesk (Windows/IIS), `onlinedavetiye.cevikpos.com`. Yayın FTP ile (GitHub Actions).
- **Giriş noktası:** `Program.cs` → servis kayıtları, güvenlik başlıkları, oturum, ek uçlar (.ics, .csv, qr, zip, robots, sitemap).

```
Program.cs                 başlangıç, güvenlik, ek adresler (bkz. Bölüm 3)
Models/                    veri şekilleri (Davetiye, Talep, SiteIcerik, SiteSayfa, çizim SVG'leri)
Services/                  depolar ve iş mantığı (bkz. Bölüm 9)
Pages/                     herkese açık sayfalar
Pages/Yonetim/             yönetim paneli (giriş gerekir)
Pages/Shared/              ortak parçalar: davetiye düzenleri, vitrin parçaları, panel iskeleti
wwwroot/assets/            CSS ve JS
wwwroot/demo/              örnek fotoğraflar; demo/k/ küçültülmüş kart görselleri
wwwroot/muzik/             hazır telifsiz müzikler
wwwroot/fonts/             yazı tipleri
App_Data/                  CANLI VERİ (git'e ve yayın paketine girmez)
araclar/                   yardımcı araçlar (sahne-uret.py, test/)
deploy/app_offline.htm     yayın sırasında gösterilen "güncelleniyor" sayfası
.github/workflows/         yayin.yml, yedek.yml, geri-yukle.yml
```

---

## 3. Herkese açık adresler

| Adres | Ne | Dosya |
|---|---|---|
| `/` | Tanıtım (vitrin) ana sayfası; `?paket=premium` gibi filtreler | `Pages/Index.cshtml(.cs)` + `Pages/Shared/_Vitrin*.cshtml` |
| `/ornek`, `/ornek-{stil}` | Satış demoları (her tasarımın örneği) | `Pages/Davetiye.cshtml` (demo kayıtlar) |
| `/{kod}` | Misafirin gördüğü davetiye. `?ad=Ahmet Bey` ile kişiye özel | `Pages/Davetiye.cshtml(.cs)` → `_DavetiyeIcerik` |
| `/{kod}` POST `Lcv` | Katılım yanıtı gönderimi | `Davetiye.cshtml.cs` → `OnPostLcv` |
| `/{kod}` POST `Album` | Anı albümüne fotoğraf yükleme | `Davetiye.cshtml.cs` → `OnPostAlbum` |
| `/{kod}/liste?a=…` | Davet sahibinin yanıt + albüm sayfası (giriş yok, anahtarla) | `Pages/Liste.cshtml(.cs)`, `wwwroot/assets/liste.*` |
| `/{kod}/liste.csv?a=…` | Yanıtları Excel'e (CSV) | `Program.cs` |
| `/{kod}/album.zip?a=…` | Albüm fotoğrafları ZIP | `Program.cs` |
| `/{kod}/takvim.ics` | Takvime ekle dosyası | `Program.cs` |
| `/{kod}/qr.png` | Davetiye QR kodu | `Program.cs`, `Services/Qr.cs` |
| `/{kod}/plan` POST | Masa/oturma planı kaydı (davet sahibi) | `Program.cs`, `Services/PlanDeposu.cs` |
| `/olustur` | Self-servis: tür → tasarım + bilgiler, canlı önizleme | `Pages/Olustur.cshtml(.cs)`, `wwwroot/assets/olustur.*` |
| `/siparis/{id}?a=…` | Sipariş durumu, havale bilgisi, "ödemeyi yaptım"; yayında olunca link + QR | `Pages/Siparis.cshtml(.cs)` |
| `/sayfa/{kod}` | Hakkımızda, KVKK, SEO sayfaları vb. (online-… sayfalarında o türün tasarım kartları) | `Pages/Sayfa.cshtml(.cs)`, `_VitrinSayfa` |
| `/tasarim/{slug}` | Her tasarımın Google'a açık tanıtım sayfası (fiyat, özellikler, benzerler) | `Pages/Tasarim.cshtml(.cs)` |
| `/tasarimlar` | Tüm tasarımlar, kategori kategori | `Pages/Tasarimlar.cshtml(.cs)` |
| `/davetiye-sozleri`, `/davetiye-sozleri/{tür}` | 300 davetiye sözü (10 tür), kopyala / bu sözle oluştur | `Pages/Sozler.cshtml(.cs)`, `Services/DavetiyeSozleri.cs` |
| `/bilgi-al` | Site içi iletişim formu | `Pages/BilgiAl.cshtml(.cs)` |
| `/hata?kod=…` | Hata sayfası (404 vb.) | `Pages/Hata.cshtml` |
| `/robots.txt`, `/sitemap.xml` | Google | `Program.cs`, `Services/SeoSayfalari.cs` |
| `/site.webmanifest`, `/site-ikonu` | Telefona ekleme simgesi | `Program.cs`, `Services/Uygulama.cs` |

---

## 4. Yönetim paneli: sayfa sayfa

Tüm `/yonetim` sayfaları giriş ister (istisna: Oturum, Kurulum, Şifre yenile). İskelet: `Pages/Shared/_YonetimDuzeni.cshtml`;
stil/betik: `wwwroot/assets/yonetim.css`, `yonetim.js`.

| Panel sayfası | Adres | Ne yapar | İşlemler (POST) | Dosya |
|---|---|---|---|---|
| Davetiyeler (ana) | `/yonetim` | Davetiye listesi, **Ödemeler** özeti, self-servis siparişler, süresi dolanlar, genel ayar | `Ayar`, `Odendi` | `Yonetim/Index` |
| Yeni / Düzenle | `/yonetim/duzenle?id=…` (`?sablon=…`, `?talep=…`) | Davetiyenin tüm alanları (bkz. aşağıda bölümler) | kaydet, `Sil`, `YeniAnahtar` | `Yonetim/Duzenle` |
| Önizle | `/yonetim/onizle?id=…` | Panel içinden davetiye önizleme | — | `Yonetim/Onizle` |
| Yanıtlar | `/yonetim/yanitlar?id=…` | LCV yanıtları, albüm fotoğrafları; CSV `/yonetim/yanitlar.csv`, ZIP `/yonetim/album.zip` | `Sil`, `FotoSil` | `Yonetim/Yanitlar` |
| Bilgi iste | `/yonetim/bilgiiste?sablon=…` | Müşteriye "şu bilgileri gönderin" mesajı | — | `Yonetim/BilgiIste` |
| Şablonlar | `/yonetim/sablonlar` | Hazır şablon listesi, sıralama | `Tasi` | `Yonetim/Sablonlar` |
| Şablon düzenle | `/yonetim/sablon?id=…` | Şablonun türü, teması, metinleri, bölümleri | kaydet, `MetniUret`, `Sil` | `Yonetim/Sablon` |
| Tasarım paketleri | `/yonetim/tasarim-paketleri` | Her tasarımın paketi + **vitrin sırası** (sıra no, öne çıkar, gizle), demo açılış sayısı | kaydet, `Sifirla`, `VitrinSifirla` |
| İndirim kodları | `/yonetim/indirim-kodlari` | Kod oluştur (paket, % ya da ₺, son gün, kullanım sınırı), durdur/başlat, sitede duyur, sil; kullanım sayacı | kaydet, `Durum`, `Duyur`, `Sil` | `Yonetim/Kuponlar` |
| Ödeme ve sipariş | `/yonetim/odeme` | Self-servis aç/kapa, banka hesapları (IBAN), sipariş notu, dekont WhatsApp düğmesi | kaydet | `Yonetim/Odeme` | `Yonetim/TasarimPaketleri` |
| Site içeriği | `/yonetim/site` | Ana sayfanın tüm metin/görselleri (bölümler aşağıda) | kaydet, `Sifirla` | `Yonetim/Site` |
| Sayfalar | `/yonetim/sayfalar` | Ek sayfalar listesi | `Tasi` | `Yonetim/Sayfalar` |
| Sayfa düzenle | `/yonetim/sayfa-duzenle/{id}` | Sayfa içeriği | kaydet, `Sil` | `Yonetim/SayfaDuzenle` |
| Sayfa önizle | `/yonetim/sayfa-onizle/{id}` | Taslak sayfa önizleme | — | `Yonetim/SayfaOnizle` |
| Talepler | `/yonetim/talepler` | Bilgi al formundan gelenler | `Isaretle`, `Sil`, `TumunuOku` | `Yonetim/Talepler` |
| Müzikler | `/yonetim/muzikler` | Kendi müzik kütüphanen | yükle, `Sil` | `Yonetim/Muzikler` |
| Marka | `/yonetim/marka` | Marka ve bakım/güncelleme sayfası | kaydet | `Yonetim/Marka` |
| Çöp kutusu | `/yonetim/cop-kutusu` | Silinen davetiyeler (30 gün) | `GeriYukle`, `Sil` | `Yonetim/CopKutusu` |
| Hesap ve şifre | `/yonetim/sifre` | Kullanıcı adı/şifre | kaydet | `Yonetim/Sifre` |
| Giriş / Çıkış | `/yonetim/oturum`, `/yonetim/cikis` | — | — | `Yonetim/Oturum`, `Cikis` |
| İlk kurulum | `/yonetim/kurulum` | İlk hesap (kod `App_Data/kurulum-kodu.txt`) | — | `Yonetim/Kurulum` |
| Şifre yenile | `/yonetim/sifre-yenile` | Kodla şifre sıfırlama | `Kod` | `Yonetim/SifreYenile` |

### Düzenle sayfasının bölümleri (yukarıdan aşağı)
Süresi doldu (pasifse) · Linki yeniden kullan · **Müşteriye teslim** (hazır mesaj) · **İsimler ve başlık** · Tür ·
Bağlantı (link) · **Tarih ve mekân** (+ *Ek etkinlik* kutusu) · **Metinler** (+ *Tasarımdaki sabit yazıları değiştir*) ·
**Tasarım** · Renk teması · Premium tasarım ayarları · **Hediye / IBAN** · **Anı albümü** · **Katılım yanıtı (LCV)** ·
**Müşteri** (yalnızca panelde: telefon, not, ücret, ödenen) · Diğer işlemler (sil, anahtar yenile).

Doğrulamalar: `Pages/Yonetim/Duzenle.cshtml.cs` (ör. ek etkinlik açıksa başlık ve tarih zorunlu, harita linki https).
Form ↔ kayıt eşlemesi: aynı dosyada `FormdanAl` / `FormaAktar`.

### Site içeriği bölümleri
Genel (logo, iletişim, WhatsApp, form, Google) · Renkler · Bölüm sırası · Giriş ekranı (hero) · Rakam şeridi ·
Tasarımlar (demo vitrini + yayındaki davetiye linkleri) · Özellikler · Karşılaştırma tablosu · Nasıl çalışır ·
Paketler ve fiyat · Sıkça sorulan sorular · Son çağrı ve alt bilgi.
Başlıklarda `*yıldız*` içindeki kelime altın vurgulu görünür.

---

## 5. Veri "tabloları" (App_Data)

Veritabanı yerine her "tablo" bir JSON dosyası ya da klasördür. **Yayın bu klasöre dokunmaz.**

| Dosya / klasör | İçerik ("tablo") | Yöneten kod |
|---|---|---|
| `davetiyeler/{id}.json` | Her davetiye bir dosya (Bölüm 6) | `Services/DavetiyeDeposu.cs` |
| `yanitlar/{id}.json` | O davetiyenin LCV yanıtları (`Yanit` listesi) | `DavetiyeDeposu` |
| `album/{id}.json` | Anı albümü fotoğraf listesi (`AlbumFoto`) | `DavetiyeDeposu` |
| `anahtarlar/` | Oturum/çerez şifreleme anahtarları (silinirse herkes panelden çıkar) | `Program.cs` (DataProtection) |
| `yuklenen/` | Yüklenen fotoğraf, müzik, video dosyaları | `Services/DosyaYukleyici.cs` |
| `silinenler/` | Çöp kutusu (`*-davetiye.json`, `*-yanitlar.json`), 30 gün | `DavetiyeDeposu` |
| `sablonlar.json` | Şablonlar (`Sablon`) | `Services/SablonDeposu.cs` |
| `site.json` | Ana sayfa içeriği (`SiteIcerik`) | `Services/SiteDeposu.cs` |
| `sayfalar.json` | Ek sayfalar (`SiteSayfa`) | `Services/SayfaDeposu.cs` |
| `talepler.json` | Bilgi al talepleri (`Talep`) | `Services/TalepDeposu.cs` |
| `kuponlar.json` | İndirim kodları (`Kupon`) | `Services/Kupon.cs` |
| `odeme.json` | Self-servis ayarı ve banka hesapları | `Services/SelfServis.cs` |
| `vitrin-sirasi.json` | Yalnızca varsayılandan farklı vitrin sırası ayarları | `Services/VitrinSirasi.cs` |
| `tasarim-paketleri.json` | Tasarım → paket seçimleri (panelden değiştirilenler) | `Services/TasarimPaketDeposu.cs` |
| `ayarlar.json` | Genel ayarlar: süre dolunca pasif/sil, marka adı, bakım sayfası metinleri | `Services/AyarDeposu.cs` |
| `kutuphane.json` + `kutuphane/` | Müzik kütüphanesi listesi + dosyaları | `Services/MuzikKutuphanesi.cs` |
| `goruntulenme.json` | Davetiye görüntülenme sayaçları | `Services/Goruntulenme.cs` |
| `plan/{id}.json` | Oturma planları | `Services/PlanDeposu.cs` |
| `yonetici.json` | Yönetici adı + şifre özeti (PBKDF2) | `Services/YoneticiDeposu.cs` |
| `bakim.htm` | Bakım/güncelleme sayfası | `Services/BakimSayfasi.cs` |
| `kurulum-kodu.txt`, `sifre-yenileme-kodu.txt` | Tek seferlik kodlar | `DavetiyeDeposu` |
| `*-surumu.txt` | Sürüm bayrakları (Bölüm 11) | ilgili depo |

---

## 6. Davetiye alanları (tam liste)

Kaynak: `Models/Davetiye.cs` → `Davetiye`. Panel formu: `DavetiyeFormu` (aynı alanların düzenlenebilir hâli).

| Grup | Alan | Anlamı |
|---|---|---|
| Kimlik | `Id` | Dosya adı (değişmez) |
| | `Kod` | Link (`/ayse-mehmet-7k3p`) |
| | `Yayinda` | Kapalıysa misafir göremez |
| | `Demo` | Satış demosu mu |
| | `SablonId` | Hangi şablondan oluşturuldu |
| | `Olusturma`, `Guncelleme` | Tarihler |
| Tür ve başlık | `Tur` | Düğün, nişan, kına, sünnet… (`Turler`) |
| | `UstBaslik` | İsimlerin üstündeki küçük yazı |
| | `Isim1`, `Isim2` | Çift / kişi isimleri |
| Metinler | `DavetMetni`, `AileMetni`, `KapanisMetni` | Davet, aile, kapanış yazıları |
| | `HikayeMetni`, `Sehirler` | Premium tasarımlar için hikâye / şehirler |
| | `YaziDegisiklikleri` | "Eski = Yeni" satırları (tasarımdaki sabit yazılar) |
| Tarih ve mekân | `Tarih` | Ana etkinlik |
| | `MekanAdi`, `Adres`, `HaritaBaglantisi` | Mekân |
| | `Program` | Saat + başlık listesi (`ProgramMaddesi`) |
| Ek etkinlik | `EkEtkinlikAcik` | İşaret kutusu |
| | `EkEtkinlikBaslik`, `EkEtkinlikTarih`, `EkEtkinlikMekan`, `EkEtkinlikAdres`, `EkEtkinlikHarita` | Kına/nikâh bilgileri. Kart için `Acik` + `Tarih` gerekir |
| Tasarım | `Stil` | Tasarım kodu (Bölüm 8) |
| | `Tema` | Renk teması (`Temalar`) |
| | `KapakYolu`, `Galeri` | Fotoğraflar |
| | `MuzikYolu`, `VideoYolu` | Medya |
| LCV | `LcvAcik`, `LcvSonTarih`, `AzamiKisi`, `LcvNotu` | Katılım formu ayarları |
| Albüm | `AlbumAcik` | Misafir fotoğraf yükleyebilir mi |
| Hediye | `HediyeMetni`, `Iban`, `IbanSahibi` | IBAN kopyalama kartı |
| Müşteri (yalnız panel) | `MusteriTelefon`, `MusteriNotu` | İletişim |
| | `Ucret`, `Odenen` | Ödeme takibi (panel ana sayfası "Ödemeler") |
| Erişim | `SahipAnahtari` | Müşteri liste linkinin anahtarı |
| Süre | `Pasif`, `PasifTarihi` | Süresi dolup pasife alındı mı |
| Self-servis | `MusteriOlusturdu` | Müşteri siteden kendisi oluşturdu |
| | `MusteriAdi` | Siparişi veren |
| | `OdemeBildirimi` | Müşterinin "ödemeyi yaptım" dediği an |
| | `KuponKodu`, `IndirimTutari` | Uygulanan indirim kodu ve düşülen tutar. `Ucret` indirimli tutardır (paket fiyatı = `Ucret + IndirimTutari`) |

Hesaplanan (kaydedilmeyen) alanlar: `EkEtkinlikVar`, `BitisZamani` (ana ve ek etkinliğin geç olanı), `SiparisNo` (Id'nin ilk 6 harfi, havale açıklaması için).

---

## 7. Diğer kayıtlar

**Yanit** (`yanitlar/{id}.json`): `Id, Ad, Geliyor, Kisi, Telefon, Not, Tarih, Guncellendi`.
Aynı tarayıcı tekrar gönderirse yeni kayıt açılmaz, mevcut güncellenir.

**AlbumFoto** (`album/{id}.json`): `Id, Yol, Ad, Tarih`.

**Talep** (`talepler.json`): `Id, AdSoyad, Telefon, Eposta, DavetTuru, Tarih, Mesaj, Kaynak, Zaman, Okundu`.

**Sablon** (`sablonlar.json`): `Id, Ad, Tur, Tema, Stil, Isim1Etiket, Isim2Etiket, UstBaslik, DavetMetni, KapanisMetni,
AileMetni, Program, HaritaBaglantisi, Kapak, Galeri, Muzik, Lcv, Hediye, Album, AzamiKisi, LcvNotu, BilgiMetni, Sira`.
`Kapak/Galeri/Muzik/Lcv/Hediye/Album` = bu şablonda o bölüm var mı.

**SiteSayfa** (`sayfalar.json`): `Id, Baslik, Kod, UstBaslik, Ozet, Icerik, GorselYolu, Yayinda, UstMenude, AltBilgide,
IletisimKutusu, PaketlerGoster, Sira, Guncelleme`.

**SiteIcerik** (`site.json`), alan grupları:
- Genel: `SiteAdi, SiteAltAdi, LogoYolu, SayfaBasligi, SayfaAciklamasi, PaylasimGorseli, UstMenuDugmesi, Menu`
- Renk / sıra: `RenkVurgu, RenkKoyu, RenkZemin, BolumSirasi`
- İletişim: `WhatsApp, WhatsAppMesaji, TasarimMesaji, IletisimYontemi, IletisimLinki, Telefon, Eposta, Adres, CalismaSaatleri, Instagram`
- Form ve KVKK: `FormBaslik, FormMetin, FormTesekkur, VeriSorumlusu, VeriSorumlusuAdres, KvkkEposta, GoogleDogrulama`
- Hero: `HeroRozet, HeroBaslik, HeroMetin, HeroDugme1, HeroDugme2, HeroMaddeler, HeroTelefon, HeroTelefonNotu, HeroOnizlemeler, OnizlemeSurumu`
- Şerit: `SeritGoster, Serit`
- Tasarım vitrini: `TasarimGoster, TasarimEtiket, TasarimBaslik, TasarimMetin, TasarimDugme, KategoriSurumu, Kategoriler`
- Özellikler: `OzellikGoster, OzellikEtiket, OzellikBaslik, OzellikMetin, Ozellikler`
- Karşılaştırma: `KarsilastirmaGoster, …Etiket, …Baslik, …Sol, …Sag, Karsilastirma`
- Adımlar: `AdimGoster, AdimEtiket, AdimBaslik, Adimlar`
- Paketler: `PaketGoster, PaketEtiket, PaketBaslik, PaketMetin, PaketNotu, PaketMesaji, Paketler` → her paket (`SitePaket`): `Ad, Aciklama, Fiyat, FiyatNotu, Ozellikler, Dugme, Onerilen`
- SSS: `SssGoster, SssEtiket, SssBaslik, Sorular`
- Son çağrı / alt: `CagriGoster, CagriUst, CagriBaslik, CagriMetin, CagriDugme, CagriGorseli, AltMetin, AltLinkler, YuzenDugme`

---

## 8. Tasarımlar: paketler, düzenler, dosyalar

Tasarım listesi (111 stil): `Models/Davetiye.cs` → `Stiller.Liste`. Paket kuralı: `Stiller.Paket()`;
panelden değiştirilen paketler `tasarim-paketleri.json`'da ve önceliklidir.

**Düzen seçimi:** `Pages/Shared/_DavetiyeIcerik.cshtml` → `Stiller.Imza(stil)` ise `_DuzenImza`, değilse `_DuzenKlasik`.

| Grup | Stiller | Paket | Görünüm dosyaları |
|---|---|---|---|
| Klasik düzen | klasik, kemer, cerceve, dantel, minimal, suluboya, mermer, monogram | Klasik | `_DuzenKlasik.cshtml`, `davetiye-klasik.css` |
| Sahneli | araba, balon, bogaz | İmza | `_SahneAraba/Balon/Bogaz.cshtml` (SVG: `araclar/sahne-uret.py`) |
| İmza (temel) | sinematik, gece, botanik, editoryal, lale, mektup, masal, yuzuk, sehzade, parti | İmza | `_DuzenImza.cshtml`, `davetiye.css` |
| Ek 1 | deco, ege, kis, sampanya, kagit, kurdele, cini, duvak, kinadesen, uzay, karinca, neon, okyanus | İmza | `_DuzenImza` + `davetiye-ek.css` |
| Ek 2 | plak, kitap, polaroid, vitray, kahve, ferman, bohca, tepsi, kale, dino, piksel, hediye | İmza | `_Ek2Perde/Kahraman/Foto`, `davetiye-ek2.css`, SVG `Models/Ek2Cizim.cs` |
| Ek 3 | saat, fener, bilet, origami, kafes, yildiz, kilit, oya, ayna, nar, kandil, cizgi, tren, sihir, dondurma | İmza | `_Ek3*`, `davetiye-ek3.css` |
| Ek 4 | maske, pelerin, yildizkiz, robot | İmza | `_Ek4*`, `davetiye-ek4.css` |
| Ek 5 | cinsiyet, leylek, dis, mevlit, besik, kep, diploma, tahta, yillik, madalya, bayrak, kunye, askermektup, kamuflaj, davul, makas, tabela, kepenk, gala, lansman | İmza | `_Ek5*`, `davetiye-ek5.css`, SVG `Models/Ek5Cizim.cs` |
| Premium 1 | hikaye, sinema, derinlik, harita, nabiz, video, mozaik, karanlikoda | Premium | `_PremiumPerde/Kahraman`, `davetiye-premium.css/js` |
| Premium 2-3 | arama, mesaj, bugu, yapboz, gungece, salla, ufle, kazi, calan, isik, kumsal, ucak | Premium | `_Premium2Perde/Kahraman`, `davetiye-premium2.css/js` |

Ortak bölümler (her düzende): `_BolumLcv`, `_BolumHediye`, `_BolumAlbum`, `_AlbumIzgara`, `_SureDoldu`, `_Simgeler`.
Ortak betik: `wwwroot/assets/davetiye.js` (açılış, geri sayım, müzik, LCV, albüm, müzik düğmesi yerleşimi).

**Açılış perdesi (`PremiumAcilis`)**: hikaye, nabiz, mozaik, karanlikoda ve Premium 2-3 (gungece hariç) misafir etkileşimi ister.
Bu yüzden ilk ekranda perdenin açık kalması normaldir.

**Vitrin kart görselleri:** fotoğraflı demolar `Kapak` alanını kullanır. Çizimli tasarımların kartı
`wwwroot/demo/k/kart-{stil}.jpg/.webp/-360.webp` (açılış ekranından üretildi). Küçültülmüş sürümler `KartGorseli()` ile seçilir.

**Demolar:** `Services/Yardimcilar.cs` içindeki örnek davetiye tanımları. `Yardimcilar.Surum` artırılınca sunucudaki
demolar bir kez yeniden oluşturulur (`App_Data/demo-surumu.txt`).

---

## 9. Servisler (arka plan kodu)

| Dosya | Görev |
|---|---|
| `DavetiyeDeposu.cs` | Davetiye, yanıt, albüm, çöp kutusu, anahtarlar, yönetici kodları; App_Data yolları (`VeriYollari`) |
| `SablonDeposu.cs` | Şablonlar, bilgi isteme ve teslim mesajları |
| `SiteDeposu.cs` | Ana sayfa içeriği + eski içerik göçleri (bayrak dosyalarıyla) |
| `SayfaDeposu.cs` | Ek sayfalar |
| `TalepDeposu.cs` | Bilgi al talepleri |
| `TasarimPaketDeposu.cs` | Tasarım → paket eşlemesi |
| `AyarDeposu.cs` | Genel ayarlar |
| `MuzikKutuphanesi.cs` | Müzik kütüphanesi |
| `SelfServis.cs` | Self-servis ayarları (`odeme.json`), paket fiyatını okuma, sipariş/yükleme IP sınırları |
| `Kupon.cs` | İndirim kodları deposu (`KuponDeposu`) ve kuralları (`KuponKurali`: geçerlilik, hesaplama, duyuru) |
| `VitrinSirasi.cs` | Vitrin sırası (varsayılan en iyiler: `EnIyiler`) |
| `PlanDeposu.cs` | Oturma planları |
| `Goruntulenme.cs` | Görüntülenme sayacı |
| `YoneticiDeposu.cs`, `YonetimOturumu.cs` | Yönetici hesabı, giriş, kilitleme |
| `DosyaYukleyici.cs` | Fotoğraf (JPG/PNG/WebP), müzik (MP3/M4A) yükleme; türü içerikten kontrol |
| `LcvSiniri.cs` | IP sınırları (LCV, albüm) |
| `Temizlik.cs` | Saatlik süre dolumu temizliği |
| `SicakTutma.cs` | Siteleri birkaç dakikada bir uyandırır (IIS uyku gecikmesine karşı) |
| `BakimSayfasi.cs` | Bakım sayfası yazıcı |
| `Vitrin.cs` | Vitrin yardımcıları (WhatsApp linki, metin biçimleme, SEO JSON-LD) |
| `TasarimKatalogu.cs` | Tasarım sayfalarının listesi (slug, tür, paket, kapak) ve kart görseli yardımcısı |
| `SeoSayfalari.cs`, `YasalSayfalar.cs` | robots/sitemap, hazır SEO ve KVKK sayfaları |
| `Yardimcilar.cs` | Tarih, harita, takvim, CSV, örnek davetiyeler, `Gorunum` yardımcıları |
| `TurkceDogrulama.cs` | Türkçe doğrulama mesajları |
| `Qr.cs` | QR üretimi |
| `Ikonlar.cs` | Panel SVG ikonları |
| `Uygulama.cs` | Telefona eklenebilir uygulama (manifest) |

---

## 10. Otomatik işler ve sınırlar

| İş | Ne zaman | Kod |
|---|---|---|
| Süre dolumu: etkinlikten 14 gün sonra pasif, kişisel veriler silinir | Saatte bir + panel açılışında | `Temizlik.cs` |
| Çöp kutusu temizliği | 30 gün | `DavetiyeDeposu` |
| Sahipsiz müşteri yüklemeleri (`m` önekli) | 2 gün sonra silinir | `DavetiyeDeposu` |
| Ödenmemiş self-servis siparişler | 7 gün sonra silinir | `DavetiyeDeposu` |
| Sıcak tutma | Birkaç dakikada bir (yalnız yayında) | `SicakTutma.cs` |
| Gece yedeği | Her gece 03:33 (İstanbul), başarısızsa yeniden | `.github/workflows/yedek.yml` |

| Sınır | Değer |
|---|---|
| LCV | IP başına saatte 15 |
| Albüm | tek seferde 20, davetiye başına 300, IP başına saatte 60 |
| Bilgi al formu | IP başına 10 dk'da 5 |
| Yeni sipariş | IP başına saatte 6 |
| Sipariş fotoğraf yükleme | IP başına saatte 40 |
| Panel girişi | 5 hatalı → 15 dk kilit |
| Fotoğraf | tarayıcıda 1800 px'e küçültülür; SVG kabul edilmez |

---

## 11. Sürüm / bayrak dosyaları

Bunlar "bir kez çalışacak" göçleri tetikler. Dosyayı silmek göçü yeniden çalıştırır.

| Dosya | Tetikleyen | Ne yapar |
|---|---|---|
| `demo-surumu.txt` | `Yardimcilar.Surum` | Demoları yeniden oluşturur |
| `sablon-surumu.txt` | `SablonDeposu` | Yeni hazır şablonları ekler |
| `sayfa-surumu.txt` | `SayfaDeposu` | Hazır sayfaları ekler |
| `paket-surumu*.txt`, `fiyat-surumu.txt` | `SiteDeposu` | Paket/fiyat metinlerini günceller |

---

## 12. Yayın, yedek, geri yükleme

| İş akışı | Tetik | Ne yapar |
|---|---|---|
| **Online Davetiye yayını** (`yayin.yml`) | `main`'e push ya da elle | Derler, değişen dosyaları FTP ile yükler, siteyi kontrol eder (HTTP 200). Elle çalıştırmada "hepsini yeniden yükle" seçeneği var |
| **Yedek (her gece)** (`yedek.yml`) | Her gece | App_Data'yı indirir, JSON'ları doğrular, şifreli olarak saklar (Actions artifact, 30 gün) + Google Drive kopyası |
| **Geri yükle** (`geri-yukle.yml`) | Yalnız elle, tarih seçerek | Önce mevcut veriyi yedekler, sonra seçilen yedeği yükler |

Gerekli sır: GitHub → Settings → Secrets → `FTP_PASSWORD` (sohbete/koda asla yazılmaz).
Yayın `App_Data`'ya dokunmaz. Yayın sırasında `deploy/app_offline.htm` kısa süre "güncelleniyor" gösterir.

---

## 13. Test betikleri

`araclar/test/` (Node + Playwright). Yerel kopya: `yenile.sh` derler ve `http://127.0.0.1:5203` üzerinde başlatır.

| Betik | Kontrol |
|---|---|
| `tara.js` | Tüm herkese açık sayfalar + demolar: 404, kırık görsel, JS hatası |
| `admin-tara.js` (`SIFRE=…`) | Panelin tüm sayfaları, CSV indirme |
| `paket4.js` | Paket sayıları ve vitrin |
| `ek/ek.js` (`SIFRE=…`) | 105 stil: ek etkinlik + yazı değiştir; `ek/sifirla.js` test davetiyesini sıfırlar |
| `vitrin.js` (`SIFRE=…`) | Vitrin sırası; sonunda varsayılana döner |
| `kupon.js` (`SIFRE=…`) | İndirim kodları uçtan uca (şerit, sipariş, sınır, hatalar); sonunda test kodlarını siler |
| `selfservis.js` (`SIFRE=…`) | Sipariş akışı uçtan uca (test IBAN'ı); sonunda siparişi kapatır |
| `canli/tara.js` | Canlı sitenin tamamı (`B=` taban adres) |
| `canli/kart.js` | Vitrinde görselsiz/kırık kart |
| `canli/cakis2.js` | Müzik düğmesi çakışması (`CIHAZ=`, `FILTRE=`) |

---

## 14. Yeni bir şey eklerken kontrol listesi

- **Davetiyeye yeni alan:** `Davetiye` + `DavetiyeFormu` + `Duzenle.cshtml.cs` (`FormdanAl`/`FormaAktar`, doğrulama) +
  `Duzenle.cshtml` + iki düzen (`_DuzenKlasik`, `_DuzenImza`) + süre dolumu temizliği (`DavetiyeDeposu` pasif temizliği).
  Varsayılan değer false/boş olmalı ki eski kayıtlar bozulmasın.
- **Yeni tasarım (stil):** `Stiller.Liste` + ilgili grup fonksiyonu (`Ek2()` vb.) + görünüm parçaları + CSS +
  demo (`Yardimcilar`) + `Surum` artır + vitrin kart görseli (`wwwroot/demo/k/`).
- **Ana sayfaya yeni bölüm:** `SiteIcerik` alanı + `SiteVarsayilan` + `Yonetim/Site` formu + `_Vitrin*` görünümü.
- **Yayından önce:** `dotnet build` (0 uyarı) → `tara.js` → `admin-tara.js` → ilgili özel test.

---

## 15. Self-servis sipariş

Müşteri kendi davetiyesini oluşturur, havale/EFT ile öder, sen onaylayınca yayına girer.

1. **Açma:** Panel → **Ödeme ve sipariş** → self-servis açık + en az bir banka hesabı. Kapalıysa sitede görünmez.
2. **Müşteri:** `/olustur` → tür seçer → tasarım seçer → bilgileri girer. Sağda **canlı önizleme** (`OnPostOnizle`).
   Fotoğraflar `OnPostYukle` ile `m` önekli dosya olarak yüklenir. "Kaydet" (`OnPostKaydet`) davetiyeyi
   **yayında değil** olarak oluşturur (`MusteriOlusturdu = true`).
3. **Sipariş sayfası:** `/siparis/{id}?a=SahipAnahtari` → fiyat (Site içeriği → Paketler), IBAN'lar, sipariş no (`SiparisNo`),
   "Ödemeyi yaptım" (`OnPostBildir` → `OdemeBildirimi`), istenirse dekontu WhatsApp'tan gönder.
4. **Sen:** Panel → Davetiyeler → siparişte **Ödendi · yayınla** (`OnPostOdendi`). Davetiye yayına girer;
   müşterinin sipariş sayfasında link + QR görünür.
5. **"Uğraşmak istemiyorum"** seçeneği mevcut iletişim akışına (WhatsApp / bilgi al formu) gider.

Dosyalar: `Pages/Olustur.*`, `Pages/Siparis.*`, `Pages/Yonetim/Odeme.*`, `Services/SelfServis.cs`,
`wwwroot/assets/olustur.css/js`. Ödeme kartla değil, havale/EFT ile (şirket kurulunca kart ödemesi eklenecek).

## 16. Vitrin sırası

- Ana sayfadaki tasarım sırası: önce **öne çıkanlar**, sonra **sıra no**, sonra diğerleri. **Gizli** olanlar vitrinde çıkmaz
  (demo adresi yine açılır).
- Varsayılan en iyi 12 tasarım `Services/VitrinSirasi.cs` → `EnIyiler` dizisinde.
- Panelden değiştirilenler `App_Data/vitrin-sirasi.json`'a yalnızca **fark** olarak yazılır; "Vitrini sıfırla" dosyayı temizler.
- Panel → Tasarım paketleri'nde her tasarımın **demo açılış sayısı** görünür: az bakılanlar pasife alma adayıdır.

## 17. İndirim kodları

- **Panel → İndirim kodları** (`/yonetim/indirim-kodlari`): kod, geçerli paket (hepsi/Klasik/İmza/Premium), yüzde ya da tutar,
  isteğe bağlı son gün ve kullanım sınırı. Kod büyük harfe çevrilir (A–Z, rakam, tire; 3–20 karakter).
- **Duyuru şeridi:** "Sitede duyur" seçili tek kod, sitenin en üstünde gerçek bilgiyle görünür
  ("İlk 100 davetiyeye %15 indirim · kalan 87 · Kod: YENI15 [Kopyala] · Hemen oluştur"). Hak bitince ya da süre dolunca kendiliğinden gizlenir.
  Yalnızca siteden sipariş açıkken görünür. Kod: `Pages/Shared/_VitrinUst.cshtml`, stil `vitrin.css` → `.v-duyuru`.
- **Uygulama:** "Hemen oluştur" → `/olustur?kupon=KOD` (kayıtta otomatik uygulanır) ya da sipariş sayfasındaki "İndirim kodunuz var mı?" alanı.
  Ödeme bildirildikten / onaylandıktan sonra kod değiştirilemez.
- **Sayım:** kullanım, kodu taşıyan siparişlerden sayılır (ödenen + bekleyen). Ödenmeden silinen sipariş hakkı geri verir.
  Kod sonradan durdurulsa ya da silinse bile verilmiş siparişin indirimi korunur.
- Panel ana sayfasındaki tutarlar indirimli tutardır (`Ucret`).

## 18. SEO: tasarım sayfaları

- Vitrindeki her tasarımın Google'a açık sayfası var: `/tasarim/{slug}` (slug = demo kodu `ornek-` olmadan; ana demo `sinematik-dugun`).
  Başlık "{Tasarım} Online {Tür} Davetiyesi", açıklama, fiyat, paket özellikleri, "Canlı demoyu izle", "Bu tasarımla oluştur" (siteden sipariş açıksa) ve 8 benzer tasarım.
- Yapılandırılmış veri: BreadcrumbList + Product/Offer (fiyat Site içeriği → Paketler'den; fiyat yoksa Product yazılmaz).
- `/tasarimlar` tüm tasarımları kategori kategori listeler; `/sayfa/online-…` sayfaları kendi türünün kartlarını gösterir; ana sayfa kartlarındaki tasarım adı ve sitenin alt bilgisindeki "Tüm tasarımlar" bu sayfalara bağlanır.
- Demo davetiyeler (`/ornek-…`) noindex kalır: Google tasarım sayfasını görür, misafir deneyimini demo linkinde yaşar.
- Liste kaynağı Site içeriği → Kategoriler. Panelde vitrinde **gizle** denen tasarım sayfası 404 olur ve sitemap'ten çıkar.
- robots: `Allow: /tasarim/`, `Allow: /tasarimlar$`. sitemap: `/tasarimlar` (0.8) + her tasarım (0.7).

## 19. SEO: davetiye sözleri

- `/davetiye-sozleri` (tüm türler) ve `/davetiye-sozleri/{dugun|nisan|soz|kina|sunnet|dogum-gunu|bebek|mezuniyet|asker-ugurlama|acilis}`.
  Her türde 5 grup × 6 = 30 söz, ipucu, 3 soruluk SSS (FAQPage verisi), o türün tasarımları ve diğer söz sayfalarına linkler.
- Sözler kodda: `Services/DavetiyeSozleri.cs`. Eklemek/değiştirmek için o dosyayı düzenleyin (panelde değil).
- **Kopyala** düğmesi panoya kopyalar. **Bu sözle oluştur** (yalnızca siteden sipariş açıkken) → `/olustur?tur=..&soz=..` ve davet metni forma hazır gelir (`OlusturModel.Soz`, en fazla 600 karakter).
- Linkler: sitenin alt bilgisi ("Davetiye sözleri"), her tasarım sayfası, `/sayfa/online-…` sayfalarındaki düğme. sitemap: 11 adres (0.8). robots: `Allow: /davetiye-sozleri`.
- Test: `araclar/test/sozler.js` (`SIFRE=…`).

