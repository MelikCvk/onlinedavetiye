# ÇevikPos Online Davetiye (onlinedavetiye.cevikpos.com)

> **Neyin nerede olduğu, arıza tablosu, veri alanları ve panel sayfaları:** [docs/SISTEM-REHBERI.md](docs/SISTEM-REHBERI.md)

ASP.NET Core 10 (Razor Pages). Ek NuGet paketi ve veritabanı yok; veriler JSON dosyalarında tutulur.
Yönetici hesabı, oturum ve panel tasarımı ÇevikPos sitesiyle (`Cevikpos` reposu) aynıdır.

- **Davetiye** `/{kod}`: zarf açılışı + müzik, geri sayım, tarih/mekân, yol tarifi, takvime ekle, program, galeri, LCV formu.
  `?ad=Ahmet Bey` eklenirse “Sevgili Ahmet Bey,” diye açılır ve isim forma hazır gelir.
- **Müşteri linki** `/{kod}/liste?a=…`: davet sahibi yanıtları ve anı albümünü giriş yapmadan görür, Excel'e / ZIP'e aktarır.
- **On beş düzen**: üç sahneli düzen (Gelin Arabası, Kapadokya, Boğaz Gecesi: açılışta canlı SVG illüstrasyon oynar,
  kamera gökyüzüne kayar; çizimler `araclar/sahne-uret.py` ile üretilir), imza düzenleri (Yıldızlı Gece, Botanik, Editoryal, Lale/Kına, Vintage Mektup, Masal, Yüzük/Nişan, Şehzade/Sünnet, Parti/Doğum günü) ortak
  animasyon motoruyla (`_DuzenImza`, `body.imzastil`) kendi açılış sahnesi, paleti, yazı tipi ve parçacık efektiyle gelir;
  ayrıca Sinematik (tam ekran fotoğraf + Ken Burns, yağan yapraklar, altın yaldızlı harf harf beliren isimler,
  halkalı geri sayım, kayan galeri, simgeli program akışı), Kemer (3B açılan mühürlü kapı, kemerli bölümler, dönen
  madalyon yazısı) ve Klasik (zarf + kartlar).
- **Kategoriler**: Tanıtım sayfasında demolar davet türüne göre (Düğün, Nişan & Söz, Kına, Sünnet, Doğum günü) sekmeli bölümlerde listelenir; hazır şablonlar da kategoriye göre gruplanır ve yeni hazır şablonlar `sablon-surumu.txt` ile mevcut kurulumlara bir kez eklenir.
- **Site içeriği (dinamik ana sayfa)**: `/yonetim/site` sayfasından logo, site adı, WhatsApp numarası ve hazır mesajlar, Google/paylaşım bilgileri, giriş ekranı, telefon önizlemesindeki demolar, rakam şeridi, kategoriler ve gösterilecek davetiyeler, özellik kartları, karşılaştırma tablosu, adımlar, SSS, son çağrı ve alt bilgi düzenlenir; bölümler tek tek gizlenebilir, satırlar eklenip silinip sıralanabilir. Üst menü linkleri, renk teması (hazır temalar ya da üç ana renk) ve bölüm sırası da buradan ayarlanır. İçerik `App_Data/site.json`da tutulur; başlıklarda `*yıldız*` içindeki kelimeler altın vurguyla gösterilir.
- **Müzikler**: `wwwroot/muzik` altında bu proje için sentezlenmiş beş telifsiz parça; panelde **Müzikler** sayfasından
  kendi şarkı kütüphanenizi yüklersiniz (`App_Data/kutuphane`, süre dolunca silinmez), her davetiyede (demolar dahil) seçilir.
- **Otomatik link**: yeni davetiyenin linki isimlerden üretilir (`/omer-ayse`, alınmışsa `/omer-ayse-2`).
  Süresi dolan davetiye ayara göre pasife alınır (aynı link “Yeniden kullan” ile yeni bilgilerle tekrar açılır) ya da silinir.
- **Satış demoları**: `/ornek` (Sinematik), `/ornek-araba`, `/ornek-kapadokya`, `/ornek-bogaz`, `/ornek-gece`, `/ornek-botanik`, `/ornek-editoryal`, `/ornek-kina`,
  `/ornek-mektup`, `/ornek-masal`, `/ornek-kemer`, `/ornek-klasik`. Fotoğraflar `wwwroot/demo` (Unsplash lisansı,
  `KAYNAK.txt`). `OrnekDavetiye.Surum` artırılınca sunucudaki demolar bir kez yeniden oluşturulur.
- **Hediye / IBAN**: misafir IBAN'ı tek dokunuşla kopyalar (IBAN kayıtta doğrulanır).
- **Anı albümü**: misafirler etkinlik günü fotoğraf yükler (telefonda küçültülür, tek seferde 20, davetiye başına 300,
  IP başına saatte 60). Fotoğrafları yalnızca davet sahibi ve panel görür; süre dolunca silinir.
- **Yönetim paneli** `/yonetim`: davetiye oluştur/düzenle/sil, tema, kapak + galeri + müzik, LCV ayarları, yanıtlar, önizleme.
- İlk açılışta `/ornek` adında yayında bir örnek davetiye oluşur (satış demosu olarak kullanılabilir).

## Sipariş akışı
1. **Bilgi iste** (`/yonetim/bilgiiste`): şablonu seç → müşteriye gidecek "şu bilgileri gönderin" mesajı hazır gelir → WhatsApp'ta gönder / kopyala.
2. **Yeni davetiye**: önce şablon seçilir; form yalnızca o şablonun alanlarını gösterir (gerekirse "Tüm alanları göster").
3. **Oluştur**: link otomatik oluşur (`/ayse-mehmet-7k3p`, sondaki rastgele ek tahmin edilmesini engeller).
   Teslim mesajı (davetiye linki + katılım listesi linki) hazır gelir; müşteri telefonu girildiyse WhatsApp doğrudan ona açılır.
4. **Süre dolumu**: etkinlikten **14 gün** sonra davetiye pasife alınır. Fotoğraf, müzik, misafir yanıtları, metinler ve adres
   silinir; misafir linki "süresi doldu" sayfası gösterir, katılım listesi linki kapanır. Panelde yalnızca isimler, tarih,
   müşteri telefonu ve notu kalır ("Süresi dolanlar"; istenirse tamamen silinir). Kontrol saatte bir ve panel açılışında yapılır.
   Örnek (`/ornek`) davetiyenin süresi dolmaz, tarihi kendiliğinden ileri alınır.

**Şablonlar** (`/yonetim/sablonlar`): tür, varsayılan tema ve metinler, isim etiketleri (Gelin/Damat, Sünnet olacak çocuğun…),
hangi bölümlerin olacağı (aile, program, konum linki, kapak, galeri, müzik, LCV) ve bilgi isteme metni. İlk açılışta 6 hazır şablon oluşur.

```
Program.cs                     uygulama, güvenlik başlıkları, oturum, .ics / .csv uçları
Models/Davetiye.cs             davetiye, yanıt, türler, temalar, panel formu
Services/DavetiyeDeposu.cs     davetiye + yanıt deposu (JSON), App_Data yolları
Services/DosyaYukleyici.cs     fotoğraf (JPG/PNG/WebP) ve müzik (MP3/M4A) yükleme
Services/SablonDeposu.cs       şablonlar, bilgi isteme ve teslim mesajları
Services/Temizlik.cs           süresi dolan davetiyeleri saatte bir pasife alır, verilerini siler
Services/Yardimcilar.cs        tarih, harita, takvim, CSV, örnek davetiye
Pages/Shared/_DavetiyeIcerik   misafirin gördüğü sayfa (panel önizlemesi de bunu kullanır)
Pages/Yonetim/                 yönetim paneli
wwwroot/                       CSS, JS, fontlar (Cormorant Garamond, Great Vibes — OFL)
App_Data/                      ÇALIŞMA VERİSİ (yayın paketine girmez, git'e girmez)
  sablonlar.json               şablonlar
  davetiyeler/{id}.json        davetiyeler
  yanitlar/{id}.json           LCV yanıtları
  album/{id}.json              anı albümü fotoğraf listesi (dosyalar yuklenen/ içinde)
  silinenler/                  elle silinen davetiye ve yanıtların yedeği (30 gün sonra kendiliğinden silinir)
  yuklenen/                    fotoğraf ve müzik dosyaları
  yonetici.json                yönetici kullanıcı adı + şifre özeti (PBKDF2)
  kurulum-kodu.txt             ilk kurulum kodu (hesap oluşunca silinir)
```

## Yerelde çalıştırma
```
dotnet run --urls http://localhost:5400
```
İlk açılışta `/yonetim` kurulum sayfasına gider; kod `App_Data/kurulum-kodu.txt` dosyasındadır.

## Yayına alma (Plesk, Windows/IIS)
**İlk kurulum (bir kez):**
1. Plesk → Web siteleri ve alan adları → **Alt alan adı ekle**: `onlinedavetiye.cevikpos.com`, belge kökü `/onlinedavetiye.cevikpos.com`.
   SSL için Let's Encrypt sertifikası alın.
2. Sunucuda **ASP.NET Core 10 Hosting Bundle** kurulu (cevikpos.com için zaten kurulu).
3. GitHub → bu repo → Settings → Secrets and variables → Actions → `FTP_PASSWORD` (cevikpos ile aynı şifre).
4. `main`'e push edin ya da Actions → “Online Davetiye yayını” → Run workflow.
5. Plesk → Dosya Yöneticisi → `onlinedavetiye.cevikpos.com/App_Data` → İzinler: uygulama havuzu kullanıcısına **yazma izni**.
6. `https://onlinedavetiye.cevikpos.com/yonetim` → kurulum kodu `App_Data/kurulum-kodu.txt` içinde.
7. cevikpos.com paneli → Ürünler → Online Davetiye: durum **Canlı**, adres `https://onlinedavetiye.cevikpos.com`.

Alan adı farklı olacaksa `.github/workflows/yayin.yml` içindeki `SITE_HOST` ve `SITE_DIR` değerlerini değiştirin.
Güncelleme yüklerken `App_Data` klasörünü **silmeyin, üzerine yazmayın**: davetiyeler, yanıtlar ve fotoğraflar oradadır.

## Güvenlik ve gizlilik
- Davetiyelerde kişisel bilgi var: `robots.txt` yalnızca ana sayfaya izin verir, davetiyeler `noindex`.
- Müşteri linki 24 karakterlik rastgele anahtarla korunur; panelden yenilenebilir (eski link kapanır).
- LCV formunda bot tuzağı ve IP başına saatte 15 yanıt sınırı var; aynı tarayıcıdan tekrar gönderim yeni kayıt açmaz, yanıtı günceller.
- Yüklenen dosyaların türü içerikten kontrol edilir; SVG kabul edilmez. Fotoğraflar tarayıcıda 1800 px'e küçültülüp yüklenir.
- Panel girişinde 5 hatalı denemeden sonra o IP 15 dakika kilitlenir; şifre değişince diğer oturumlar kapanır.

## Ek sayfalar ve paketler

- **Yönetim → Sayfalar**: Hakkımızda, İletişim, KVKK gibi sayfalar (`/sayfa/{adres}`). Basit biçim: `## başlık`, `- madde`, `> alıntı`, `**kalın**`, `[yazı](adres)`. Taslaklar yalnızca panel önizlemesinde görünür; yayındakiler seçime göre üst menüye ve alt bilgiye otomatik eklenir. İletişim kartları ve paketler sayfaya tek tıkla eklenebilir. Veri: `App_Data/sayfalar.json`.
- **Site içeriği → Paketler ve fiyat**: ana sayfada açılıp kapatılabilen paket kartları. Fiyat boşsa “Fiyat için yazın” görünür; düğme WhatsApp'ı `{paket}` adıyla açar.
- **Site içeriği → Genel → İletişim bilgileri**: telefon, e-posta, Instagram, adres, çalışma saatleri.

## Bilgi al formu ve Google

- **Site içi form** (`/bilgi-al`): “Bilgi al” düğmeleri artık dış siteye gitmez. Site içeriği → Genel'de “WhatsApp'ı açsın” ya da “Site içi formu açsın” seçilir; numara yoksa her zaman form açılır. Talepler **Yönetim → Talepler**'e düşer (`App_Data/talepler.json`), okunmamış sayısı menüde görünür. Gizli tuzak alanı, süre kontrolü ve IP başına 10 dakikada 5 talep sınırı vardır.
- **Google**: `/robots.txt` yalnızca tanıtım sayfalarını açar (davetiyeler kapalı), `/sitemap.xml` ana sayfa + yayındaki sayfaları listeler. Her vitrin sayfasında canonical, Open Graph, işletme/web sitesi JSON-LD; ana sayfada SSS (FAQPage), alt sayfalarda breadcrumb verisi bulunur.
- **Search Console**: Site içeriği → Genel → “Google Search Console doğrulama kodu” alanına HTML etiketini yapıştırın, sonra Search Console'da `sitemap.xml` gönderin.
- **Hazır anahtar kelime sayfaları**: online düğün, nişan, kına, sünnet ve doğum günü davetiyesi sayfaları (`/sayfa/online-…`) yayında gelir; Sayfalar'dan düzenlenebilir.
