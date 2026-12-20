# Online Davetiye — çalışma notları

ASP.NET Core 10 Razor Pages, veritabanı yok (App_Data/*.json). Ayrıntı: README.md.

## Kurallar
- Çalışan yapıyı bozma; her değişikliği teslimden önce test et. Yanıtlar kısa ve Türkçe.
- Sır (FTP şifresi, API anahtarı) sohbete yazılmaz; FTP bilgileri yalnızca GitHub Secrets'ta.
- Yayın: `main`'e push → `.github/workflows/yayin.yml` FTP ile değişen dosyaları yükler. Kullanıcı onayı olmadan main'e push yok.
- Hukuki: sahte üstü çizili indirim ya da bitmeyen "ilk 10 müşteri" vaadi yok.

## Yapı
- Davetiye modeli `Models/Davetiye.cs`; yeni alan eklerken varsayılan false/boş olmalı (eski JSON'lar bozulmasın).
- İki düzen: `_DuzenKlasik`, `_DuzenImza` (premium dahil); seçim `_DavetiyeIcerik.cshtml`.
- Demo verisi `Yardimcilar.Surum` artınca yeniden üretilir; site metni göçleri bayrak dosyasıyla (`SiteDeposu.cs`).
- Vitrin kart görselleri `wwwroot/demo/k/` (çizimli tasarımlar için `kart-{stil}.*`).
- Vitrin sırası `Services/VitrinSirasi.cs` (stil başına sıra no / öne çıkar / gizle; panel: Tasarım paketleri). Varsayılan öne çıkanlar `EnIyiler`; yalnızca farklar `App_Data/vitrin-sirasi.json`.

## Test (yerel kopya, port 5203)
- `araclar/test/yenile.sh` kopyalar, derler, başlatır (`S` = çalışma klasörü).
- `node tara.js` genel tarama · `SIFRE=… node admin-tara.js` panel · `node paket4.js` paket sayıları
- `SIFRE=… node ek/ek.js` 105 stil + ek etkinlik + yazı değiştir (test davetiye kimliği betikte) · `ek/sifirla.js`
- `SIFRE=… node vitrin.js` vitrin sırası (sonunda varsayılana döner)
- `canli/tara.js`, `canli/kart.js`, `canli/cakis2.js`: `B=` taban adresi (varsayılan canlı site).
- Çıktının yalnızca özet satırlarını oku (token tasarrufu).

## Sıradaki işler
1. Self-servis: tasarım seç → bilgileri gir → canlı önizleme → ödeme → otomatik yayın + link. Şirket yok: önce havale/EFT, panelden tek tıkla "ödendi". "Siz yapın" seçeneği her adımda.
