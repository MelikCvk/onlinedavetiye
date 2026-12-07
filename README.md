# ÇevikPos Online Davetiye (onlinedavetiye.cevikpos.com)

ASP.NET Core 10 (Razor Pages). Ek NuGet paketi ve veritabanı yok; veriler JSON dosyalarında tutulur.
Yönetici hesabı, oturum ve panel tasarımı ÇevikPos sitesiyle (`Cevikpos` reposu) aynıdır.

- **Davetiye** `/{kod}`: zarf açılışı + müzik, geri sayım, tarih/mekân, yol tarifi, takvime ekle, program, galeri, LCV formu.
  `?ad=Ahmet Bey` eklenirse “Sevgili Ahmet Bey,” diye açılır ve isim forma hazır gelir.
- **Müşteri linki** `/{kod}/liste?a=…`: davet sahibi yanıtları giriş yapmadan görür, Excel'e aktarır.
- **Yönetim paneli** `/yonetim`: davetiye oluştur/düzenle/sil, tema, kapak + galeri + müzik, LCV ayarları, yanıtlar, önizleme.
- İlk açılışta `/ornek` adında yayında bir örnek davetiye oluşur (satış demosu olarak kullanılabilir).

```
Program.cs                     uygulama, güvenlik başlıkları, oturum, .ics / .csv uçları
Models/Davetiye.cs             davetiye, yanıt, türler, temalar, panel formu
Services/DavetiyeDeposu.cs     davetiye + yanıt deposu (JSON), App_Data yolları
Services/DosyaYukleyici.cs     fotoğraf (JPG/PNG/WebP) ve müzik (MP3/M4A) yükleme
Services/Yardimcilar.cs        tarih, harita, takvim, CSV, örnek davetiye
Pages/Shared/_DavetiyeIcerik   misafirin gördüğü sayfa (panel önizlemesi de bunu kullanır)
Pages/Yonetim/                 yönetim paneli
wwwroot/                       CSS, JS, fontlar (Cormorant Garamond, Great Vibes — OFL)
App_Data/                      ÇALIŞMA VERİSİ (yayın paketine girmez, git'e girmez)
  davetiyeler/{id}.json        davetiyeler
  yanitlar/{id}.json           LCV yanıtları
  silinenler/                  silinen davetiye ve yanıtların yedeği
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
