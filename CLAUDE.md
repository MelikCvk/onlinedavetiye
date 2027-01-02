# Online Davetiye — çalışma notları

ASP.NET Core 10 Razor Pages, veritabanı yok (App_Data/*.json). Ayrıntı: README.md.

## Kurallar
- **README.md sistem rehberidir; her değişiklikle birlikte, aynı commit içinde güncellenir:**
  1. Yeni ekran, ayar, tablo, adres veya kural eklendiyse "Nereyi değiştireceğim?" tablosuna satır ekleyin (arıza bilgisi de varsa arıza tablosuna).
  2. "Son değişiklikler" tablosunun en üstüne tarih, ne değişti ve nerede olduğunu yazın.
  3. `python3 araclar/rehber.py` çalıştırın. Satır numaralarını ve `otomatik` işaretli tabloları o yazar; elle düzenlemeyin. Kaybolan bir yer varsa söyler.
  4. Koda bağlantı şöyle yazılır: `[[dosya/yolu.cs|satırda geçen metin]]`.
- Çalışan yapıyı bozma; her değişikliği teslimden önce test et. Yanıtlar kısa ve Türkçe.
- Sır (FTP şifresi, API anahtarı) sohbete yazılmaz; FTP bilgileri yalnızca GitHub Secrets'ta.
- Yayın: `main`'e push → `.github/workflows/yayin.yml` FTP ile değişen dosyaları yükler. Kullanıcı onayı olmadan main'e push yok.
- Hukuki: sahte üstü çizili indirim ya da bitmeyen "ilk 10 müşteri" vaadi yok.

## Yapı
- Davetiye modeli `Models/Davetiye.cs`; yeni alan eklerken varsayılan false/boş olmalı (eski JSON'lar bozulmasın).
- İki düzen: `_DuzenKlasik`, `_DuzenImza` (premium dahil); seçim `_DavetiyeIcerik.cshtml`.
- Demo verisi `Yardimcilar.Surum` artınca yeniden üretilir; site metni göçleri bayrak dosyasıyla (`SiteDeposu.cs`).
- Vitrin kart görselleri `wwwroot/demo/k/` (çizimli tasarımlar için `kart-{stil}.*`).
- Self-servis: `/olustur` (tür → tasarım + bilgiler, canlı önizleme iframe'e POST) → `/siparis/{id}?a=SahipAnahtari` (havale/EFT, "ödemeyi yaptım", yayında olunca link+QR). Ayarlar `Services/SelfServis.cs` → `App_Data/odeme.json` (panel: Ödeme ve sipariş). Panel Davetiyeler'de "Ödendi · yayınla". Fiyat = Site içeriği → Paketler. Müşteri yüklemeleri `m` önekli; sahipsizler 2, ödenmeyen siparişler 7 gün sonra temizlenir.
- İndirim kodları `Services/Kupon.cs` → `App_Data/kuponlar.json` (panel: İndirim kodları, `/yonetim/indirim-kodlari`). Duyuru şeridi `_VitrinUst`; sipariş sayfasında uygulanır; `Ucret` indirimli, `IndirimTutari` düşülen. Test: `araclar/test/kupon.js`.
- SEO tasarım sayfaları `/tasarim/{slug}` + `/tasarimlar` (`Services/TasarimKatalogu.cs`, `Pages/Tasarim*.cshtml`); sitemap/robots `Services/Vitrin.cs` → `Seo`.
- Davetiye sözleri `/davetiye-sozleri/{tür}` (`Services/DavetiyeSozleri.cs`, `Pages/Sozler.cshtml`); "Bu sözle oluştur" → `/olustur?soz=`. Test: `sozler.js`, `seo.js`.
- Klasik paket = yeni Türk sanatları koleksiyonu (`Stiller.KlasikYeni`: tezhip, ebru, kubbe, hat, sirma, kilim, yazma, telkari). Görseller `wwwroot/img/klasik/{stil}-a.webp` (kapak) ve `-b.webp` (iç zemin); promptlar `docs/KLASIK-GORSEL-PROMPTLARI.md`. Perde `_KlasikPerde.cshtml`, stil `davetiye-klasik2.css` (sınıflar `kperde-*`; `.perde` imza düzenine ait). Eski 8 Klasik (`Stiller.Emekli`) vitrinde varsayılan gizli, mevcut davetiyeler çalışır. Kart görselleri `demo/k/kart-{stil}.*`.
- Vitrin sırası `Services/VitrinSirasi.cs` (stil başına sıra no / öne çıkar / gizle; panel: Tasarım paketleri). Varsayılan öne çıkanlar `EnIyiler`; yalnızca farklar `App_Data/vitrin-sirasi.json`.

- Marka: **Sahrelya** (bir ÇevikPos markası). Varsayılanlar `SiteVarsayilan`; eski kayıtlar `SiteDeposu.MarkayiGuncelle` ile bir kez geçer (`App_Data/marka-surumu.txt`). Alan adı sahrelya.com.tr (yayın klasörü /sahrelya.com.tr/); eski onlinedavetiye.cevikpos.com `App_Data/yonlendir.txt` ile 301 verir, www → çıplak alan adı (Program.cs). Taşıma iş akışı: tasi.yml.

## Test (yerel kopya, port 5203)
- `araclar/test/yenile.sh` kopyalar, derler, başlatır (`S` = çalışma klasörü).
- `node tara.js` genel tarama · `SIFRE=… node admin-tara.js` panel · `node paket4.js` paket sayıları
- `SIFRE=… node ek/ek.js` 105 stil + ek etkinlik + yazı değiştir (test davetiye kimliği betikte) · `ek/sifirla.js`
- `SIFRE=… node vitrin.js` vitrin sırası (sonunda varsayılana döner)
- `SIFRE=… node selfservis.js` sipariş akışı uçtan uca (test IBAN'ı; sonunda siparişi kapatır)
- `canli/tara.js`, `canli/kart.js`, `canli/cakis2.js`: `B=` taban adresi (varsayılan canlı site).
- Çıktının yalnızca özet satırlarını oku (token tasarrufu).

## Sıradaki işler
- (Kullanıcıyla belirlenecek. Self-servis yapıldı: canlıda panelden hesap girilip açılmalı.)
