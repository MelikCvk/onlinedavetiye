using System.ComponentModel.DataAnnotations;

namespace DavetiyeWeb.Models;

/// <summary>Bir davetiye sayfası. App_Data/davetiyeler/{Id}.json dosyasında tutulur.</summary>
public class Davetiye
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    /// <summary>Adresteki kısa ad: davetiye.cevikpos.com/{Kod}</summary>
    public string Kod { get; set; } = "";
    public bool Yayinda { get; set; }

    public string Tur { get; set; } = "dugun";
    public string UstBaslik { get; set; } = "Evleniyoruz";
    public string Isim1 { get; set; } = "";
    public string Isim2 { get; set; } = "";
    public string DavetMetni { get; set; } = "";
    public string AileMetni { get; set; } = "";
    public string KapanisMetni { get; set; } = "";

    /// <summary>Türkiye saatiyle etkinlik başlangıcı.</summary>
    public DateTime Tarih { get; set; }
    public string MekanAdi { get; set; } = "";
    public string Adres { get; set; } = "";
    /// <summary>İsteğe bağlı Google Haritalar bağlantısı; boşsa adresten üretilir.</summary>
    public string HaritaBaglantisi { get; set; } = "";
    public List<ProgramMaddesi> Program { get; set; } = [];

    /// <summary>İsteğe bağlı ikinci etkinlik (ör. düğün davetiyesinde kına gecesi ya da nikâh): ayrı tarih ve mekân kartı.</summary>
    public bool EkEtkinlikAcik { get; set; }
    public string EkEtkinlikBaslik { get; set; } = "";
    public DateTime? EkEtkinlikTarih { get; set; }
    public string EkEtkinlikMekan { get; set; } = "";
    public string EkEtkinlikAdres { get; set; } = "";
    public string EkEtkinlikHarita { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore]
    public bool EkEtkinlikVar => EkEtkinlikAcik && EkEtkinlikTarih is not null;

    /// <summary>Tasarımdaki sabit yazıları değiştirir: her satır "Eski yazı = Yeni yazı".</summary>
    public string YaziDegisiklikleri { get; set; } = "";

    public string Tema { get; set; } = "altin";
    /// <summary>Sayfa düzeni: "klasik" (zarf + kartlar) ya da "kemer" (mühürlü kapı + kemerli tam ekran bölümler).</summary>
    public string Stil { get; set; } = "klasik";
    public string? KapakYolu { get; set; }
    public List<string> Galeri { get; set; } = [];
    public string? MuzikYolu { get; set; }
    /// <summary>Premium "Video Kapak" düzeninde kapakta sessiz dönen video (MP4).</summary>
    public string? VideoYolu { get; set; }
    /// <summary>Premium "Hikâyemiz": her satır bir hikâye karesinin yazısı (boşsa hazır metinler).</summary>
    public string HikayeMetni { get; set; } = "";
    /// <summary>Premium "Yollarımız Kesişti": "İzmir, Ankara, İstanbul" — birinci kişinin, ikinci kişinin ve etkinliğin şehri.</summary>
    public string Sehirler { get; set; } = "";

    public bool LcvAcik { get; set; } = true;
    public DateTime? LcvSonTarih { get; set; }
    public int AzamiKisi { get; set; } = 5;
    public string LcvNotu { get; set; } = "";

    /// <summary>Anı albümü: misafirler etkinlik günü fotoğraf yükler, yalnızca davet sahibi görür.</summary>
    public bool AlbumAcik { get; set; }
    public const int AzamiAlbum = 300;

    /// <summary>Albüme yükleme etkinlik günü başlar, davetiye kapanana kadar sürer.</summary>
    public DateTime AlbumAcilis => Tarih.Date;
    public bool AlbumYuklenebilir(DateTime simdi) => AlbumAcik && !Demo && simdi >= AlbumAcilis && simdi < BitisZamani;

    /// <summary>Hediye / takı yerine para göndermek isteyenler için IBAN (isteğe bağlı).</summary>
    public string HediyeMetni { get; set; } = "";
    public string Iban { get; set; } = "";
    public string IbanSahibi { get; set; } = "";

    /// <summary>Davet sahibinin yanıt listesini gördüğü gizli bağlantının anahtarı.</summary>
    public string SahipAnahtari { get; set; } = YeniAnahtar();
    /// <summary>Yalnızca panelde görünür: müşteri adı, telefon, ücret vb.</summary>
    public string MusteriNotu { get; set; } = "";
    /// <summary>Teslim mesajı WhatsApp'ta doğrudan bu numaraya açılır. Yalnızca panelde görünür.</summary>
    public string MusteriTelefon { get; set; } = "";
    /// <summary>Yalnızca panelde: siparişin ücreti ve şimdiye kadar tahsil edilen tutar (₺).</summary>
    public decimal Ucret { get; set; }
    public decimal Odenen { get; set; }
    /// <summary>"" (ücret girilmemiş), "odendi", "kismi" ya da "bekliyor".</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string OdemeDurumu => Ucret <= 0 ? "" : Odenen >= Ucret ? "odendi" : Odenen > 0 ? "kismi" : "bekliyor";
    [System.Text.Json.Serialization.JsonIgnore]
    public decimal KalanOdeme => Math.Max(0, Ucret - Odenen);
    public string? SablonId { get; set; }

    /// <summary>Müşteri siteden kendisi oluşturdu (self-servis sipariş): ödeme onaylanınca panelden yayına alınır.</summary>
    public bool MusteriOlusturdu { get; set; }
    /// <summary>Self-servis siparişte müşterinin adı soyadı.</summary>
    public string MusteriAdi { get; set; } = "";
    /// <summary>Müşteri "ödemeyi yaptım" dediği an (panelde kontrol edilir).</summary>
    public DateTime? OdemeBildirimi { get; set; }
    /// <summary>Siparişte uygulanan indirim kodu (boşsa yok).</summary>
    public string KuponKodu { get; set; } = "";
    /// <summary>Paket fiyatından düşülen tutar; Ucret indirimli tutardır (paket fiyatı = Ucret + IndirimTutari).</summary>
    public decimal IndirimTutari { get; set; }
    /// <summary>Havale açıklaması ve yazışmalar için kısa sipariş numarası.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string SiparisNo => Id.Length >= 6 ? Id[..6].ToUpperInvariant() : Id.ToUpperInvariant();

    /// <summary>Süresi dolup verileri silinen davetiye: misafirler açamaz, panelde yalnızca kaydı kalır.</summary>
    public bool Pasif { get; set; }
    public DateTime? PasifTarihi { get; set; }
    /// <summary>Örnek (demo) davetiye: süresi dolmaz, tarihi kendiliğinden ileri alınır.</summary>
    public bool Demo { get; set; }

    /// <summary>Etkinlikten sonra davetiyenin açık kalacağı gün sayısı.</summary>
    public const int SaklamaGunu = 14;

    /// <summary>Bu andan itibaren davetiye kapanır ve verileri silinir (Türkiye saati).</summary>
    public DateTime BitisZamani => (EkEtkinlikVar && EkEtkinlikTarih!.Value > Tarih ? EkEtkinlikTarih.Value : Tarih).Date.AddDays(SaklamaGunu + 1);

    public bool SuresiDoldu(DateTime simdi) => Pasif || (!Demo && simdi >= BitisZamani);

    public DateTime Olusturma { get; set; }
    public DateTime Guncelleme { get; set; }

    public string Isimler => string.IsNullOrWhiteSpace(Isim2) ? Isim1.Trim() : $"{Isim1.Trim()} & {Isim2.Trim()}";

    /// <summary>LCV formu şu an doldurulabilir mi (Türkiye saatine göre).</summary>
    public bool LcvAlinabilir(DateTime simdi) =>
        LcvAcik && simdi < Tarih && (LcvSonTarih is null || simdi < LcvSonTarih.Value.Date.AddDays(1));

    public static string YeniAnahtar() =>
        Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)).ToLowerInvariant();
}

public class ProgramMaddesi
{
    public string Saat { get; set; } = "";
    public string Baslik { get; set; } = "";
}

/// <summary>Bir misafirin katılım yanıtı. App_Data/yanitlar/{davetiyeId}.json</summary>
public class Yanit
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Ad { get; set; } = "";
    public bool Geliyor { get; set; }
    public int Kisi { get; set; }
    public string Telefon { get; set; } = "";
    public string Not { get; set; } = "";
    public DateTime Tarih { get; set; }
    public bool Guncellendi { get; set; }
}

/// <summary>Misafirin anı albümüne yüklediği fotoğraf. App_Data/album/{davetiyeId}.json</summary>
public class AlbumFoto
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Yol { get; set; } = "";
    /// <summary>Yükleyenin yazdığı isim (isteğe bağlı).</summary>
    public string Ad { get; set; } = "";
    public DateTime Tarih { get; set; }
}

public record YanitOzeti(int Yanit, int GelenYanit, int GelenKisi, int Gelmeyen)
{
    public static YanitOzeti Hesapla(IReadOnlyCollection<Yanit> l) => new(
        l.Count,
        l.Count(y => y.Geliyor),
        l.Where(y => y.Geliyor).Sum(y => y.Kisi),
        l.Count(y => !y.Geliyor));
}

/// <summary>Davetiye türleri ve her biri için hazır başlıklar.</summary>
public static class Turler
{
    public static readonly IReadOnlyList<(string Kod, string Ad, string Baslik, string Metin, bool CiftIsim)> Liste =
    [
        ("dugun", "Düğün", "Evleniyoruz",
            "Hayatımızın en özel gününde sevincimizi sizinle paylaşmak istiyoruz. Düğün törenimizde sizleri de aramızda görmekten mutluluk duyarız.", true),
        ("nisan", "Nişan", "Nişanlanıyoruz",
            "Hayatımızı birleştirme yolundaki ilk adımımızda sizleri de yanımızda görmek istiyoruz.", true),
        ("kina", "Kına gecesi", "Kına gecemize davetlisiniz",
            "Gelinimizin kınasını birlikte yakmak, bu güzel geceyi birlikte yaşamak dileğiyle.", true),
        ("soz", "Söz", "Söz törenimize davetlisiniz",
            "Ailelerimizin bir araya geleceği bu güzel günde sizleri de aramızda görmek isteriz.", true),
        ("sunnet", "Sünnet", "Sünnet düğünümüze davetlisiniz",
            "Oğlumuzun sünnet düğününde mutluluğumuzu sizinle paylaşmak istiyoruz.", false),
        ("dogumgunu", "Doğum günü", "Doğum günü partisine davetlisiniz",
            "Yeni yaşımı sevdiklerimle kutlamak istiyorum. Sen de gel, birlikte eğlenelim!", false),
        ("bebek", "Bebek & baby shower", "Minik misafirimizi birlikte karşılayalım",
            "Ailemizin en yeni üyesini sevdiklerimizle birlikte karşılamak istiyoruz. Bu mutlu günümüzde sizi de aramızda görmek isteriz.", false),
        ("mezuniyet", "Mezuniyet", "Mezuniyet kutlamasına davetlisiniz",
            "Yılların emeği taçlanıyor! Bu gurur dolu günü sevdiklerimle birlikte kutlamak istiyorum.", false),
        ("asker", "Asker uğurlama", "Askerimizi uğurluyoruz",
            "Vatan görevine uğurlayacağımız aslanımız için düzenlediğimiz uğurlama yemeğinde sizleri de aramızda görmek isteriz.", false),
        ("acilis", "Açılış & kurumsal", "Açılışımıza davetlisiniz",
            "Yeni yolculuğumuzun ilk gününde sizleri de aramızda görmekten mutluluk duyarız.", false),
        ("diger", "Diğer", "Davetlisiniz",
            "Bu özel günümüzde sizleri de aramızda görmekten mutluluk duyarız.", false)
    ];

    public static bool Var(string? kod) => Liste.Any(t => t.Kod == kod);
    public static string Ad(string? kod) => Liste.FirstOrDefault(t => t.Kod == kod).Ad ?? "Davetiye";
}

/// <summary>Davetiye sayfasının renk temaları. Asıl renkler davetiye.css içindedir.</summary>
public static class Temalar
{
    public static readonly IReadOnlyList<(string Kod, string Ad, string Zemin, string Vurgu)> Liste =
    [
        ("altin", "Krem & altın", "#f8f3ea", "#b08d57"),
        ("gul", "Pudra & gül", "#fbf1f0", "#c0727a"),
        ("gece", "Gece mavisi", "#14213d", "#d4b483"),
        ("zeytin", "Zeytin yeşili", "#f3f4ec", "#6b7a4b"),
        ("lavanta", "Lavanta", "#f4f1f8", "#7f6aa8"),
        ("bordo", "Bordo", "#2a0f16", "#d9a86c")
    ];

    public static bool Var(string? kod) => Liste.Any(t => t.Kod == kod);
}

/// <summary>Davetiye sayfasının düzenleri.</summary>
public static class Stiller
{
    public static readonly IReadOnlyList<(string Kod, string Ad, string Aciklama)> Liste =
    [
        ("sinematik", "Sinematik", "Tam ekran fotoğraf, yağan yapraklar, altın yaldızlı isimler, animasyonlu bölümler"),
        ("klasik", "Klasik", "Zarf açılışı, alt alta kartlar"),
        ("kemer", "Kemer", "Mühürlü kapı açılışı, kemerli çerçeve, her bölüm tam ekran"),
        ("cerceve", "Altın Çerçeve", "Çift altın çerçeveli kartlar, köşe süslemeleri; sade ve zarif"),
        ("dantel", "Dantel", "Dantel kenarlı kartlar, yuvarlak fotoğraf; romantik ve hafif"),
        ("minimal", "Modern Minimal", "Bol boşluk, ince çizgiler, büyük harfli modern yazı"),
        ("suluboya", "Suluboya", "Köşelerde yumuşak suluboya lekeleri; pastel ve ferah"),
        ("mermer", "Mermer & Altın", "Beyaz mermer dokusu, altın çizgiler, el yazısı isimler"),
        ("monogram", "Monogram", "Baş harflerinizle mühür gibi monogram açılışı; asil ve klasik"),
        ("tezhip", "Tezhip", "Lacivert ve altın varak tezhip; kapak iki kanat gibi açılır"),
        ("ebru", "Ebru", "Su üstünde boya: dokunduğunuz yerden ebru dalgası yayılır"),
        ("kubbe", "Kubbe", "Kalem işi kubbe süslemesi döner, içeri süzülürsünüz"),
        ("hat", "Hat ve Mühür", "Aharlı kâğıt, mürekkep ve mum mühür; mühür kırılır, kâğıt açılır"),
        ("sirma", "Sırma", "Bordo kadife, altın sırma işleme; perdeler iki yana açılır"),
        ("kilim", "Kilim", "El dokuması kilim sıra sıra kayarak açılır; sıcak Anadolu renkleri"),
        ("yazma", "Yazma ve Oya", "Kalıp baskı yazma ve iğne oyası; katlı örtü kalkarak açılır"),
        ("telkari", "Telkari", "Gümüş telkari kapaklar zümrüt kadifenin üstünde açılır"),
        ("gece", "İmza · Yıldızlı Gece", "Gece mavisi gökyüzü, parıldayan ve kayan yıldızlar, ay ışığında altın isimler"),
        ("botanik", "İmza · Botanik", "Açılan yeşil dallar, suluboya yapraklar, uçuşan kelebekler, kemerli fotoğraf"),
        ("editoryal", "İmza · Editoryal", "Dergi kapağı gibi: dev tipografi, siyah-beyaz fotoğraflar, kayan yazı şeridi"),
        ("lale", "İmza · Lale (Kına)", "Bordo-altın Osmanlı motifleri, sallanan fenerler, yükselen altın kıvılcımlar"),
        ("mektup", "İmza · Vintage Mektup", "Mühürlü zarf açılır, mektup çıkar; daktilo yazısı, posta pulu, polaroid"),
        ("masal", "İmza · Masal (Sünnet & Doğum günü)", "Hediye kutusu açılır, konfeti patlar, balonlar uçar; renkli ve neşeli"),
        ("yuzuk", "İmza · Yüzük (Nişan)", "Kadife yüzük kutusu açılır, pırlanta parlar; rose gold renkler, yüzük çerçeveli fotoğraf"),
        ("sehzade", "İmza · Şehzade (Sünnet)", "Kırmızı kadife perde aralanır, altın taç belirir; lacivert-altın saray havası"),
        ("parti", "İmza · Parti (Doğum günü)", "Mumlu pasta: mumları üfleyince konfeti patlar; bayraklar, parlak balonlar"),
        ("araba", "İmza · Gelin Arabası", "Çiçekli gelin arabası gün batımında sahil yolunda uzaklaşır, kamera gökyüzüne kayar, isimler belirir"),
        ("balon", "İmza · Kapadokya", "Gün doğumunda peribacalarının üzerinden sıcak hava balonları yükselir"),
        ("bogaz", "İmza · Boğaz Gecesi", "Işıklı köprünün altından vapur geçer, gökyüzünde havai fişekler patlar"),
        // Premium koleksiyon: tamamı sinematik sahneli, yalnızca Premium pakette
        ("hikaye", "Premium · Hikâyemiz (Düğün)", "Instagram hikâyesi gibi tam ekran, dokundukça ilerleyen kareler: tanışmanızdan düğün gününe"),
        ("sinema", "Premium · Kaydırdıkça Sinema (Düğün)", "Aşağı kaydırdıkça fotoğraflar büyür, yazılar sahne sahne girer; bir film açılışı gibi"),
        ("derinlik", "Premium · Derinlik (Düğün)", "Telefonu eğdikçe kart, fotoğraf ve altın yaldız ayrı katmanlarda süzülür; elde tutulan gerçek kart hissi"),
        ("harita", "Premium · Yollarımız Kesişti (Nişan)", "İki şehirden çıkan iki yol harita üzerinde ilerler, etkinlik şehrinde kalp olarak birleşir"),
        ("nabiz", "Premium · Kalp Atışı (Kına)", "Ekrana basılı tutun: kalp atışı hızlanır, telefon titrer, davetiye nabızla açılır"),
        ("video", "Premium · Video Kapak (Sünnet)", "Kapakta fotoğraf yerine sizin videonuz sessizce döner; isimler videonun üzerinde"),
        ("mozaik", "Premium · Anı Mozaiği (Doğum günü)", "Yüzlerce küçük fotoğraf uçuşarak birleşir ve kapak fotoğrafını oluşturur"),
        ("karanlikoda", "Premium · Karanlık Oda (Bebek)", "Kırmızı ışıklı karanlık odada fotoğraf banyo edilir; minik misafir yavaş yavaş belirir"),
        // Premium ikinci koleksiyon
        ("arama", "Premium · Gelen Arama (Düğün)", "Telefon çalar: “Ayşe & Emre arıyor”. Cevapla’ya basınca çiftin müjdesi ekrana yazılır, davetiye açılır"),
        ("mesaj", "Premium · Mesajlaşma (Söz)", "Çiftin sohbeti “yazıyor…” balonlarıyla akar; davetiye bir mesaj olarak gelir"),
        ("bugu", "Premium · Buğulu Cam (Nişan)", "Buğulanmış camı parmağınızla silin; arkasından fotoğrafınız ve isimler belirir"),
        ("yapboz", "Premium · Son Parça (Düğün)", "Fotoğrafınız bir yapboz; son parçayı yerine sürükleyen misafir davetiyeyi açar"),
        ("gungece", "Premium · Gün Batımından Geceye (Kına)", "Parmağınızı kaydırdıkça mekân gün ışığından fenerli, yıldızlı bir kına gecesine döner"),
        ("salla", "Premium · Telefonu Salla (Sünnet)", "Telefonu sallayan misafirin ekranında altın konfeti patlar, davetiye açılır"),
        ("ufle", "Premium · Mumları Üfle (Doğum günü)", "Telefona üfleyin: pastadaki mumlar tek tek söner, kutlama başlar"),
        ("kazi", "Premium · Kazı Kazan (Bebek)", "Altın kaplamayı parmağınızla kazıyınca büyük haber ve tarih ortaya çıkar"),
        // Premium üçüncü koleksiyon
        ("calan", "Premium · Şimdi Çalıyor (Düğün)", "Müzik çalar ekranı: “Bizim Şarkımız” çalarken hikâyeniz şarkı sözü gibi satır satır akar"),
        ("isik", "Premium · El Feneri (Kına)", "Ekran karanlık; misafirin parmağı bir fener gibi ışık tutar, fotoğraf ve isimler karanlıktan belirir"),
        ("kumsal", "Premium · Kumsala Yazı (Nişan)", "Misafir kuma parmağıyla çizer, dalga gelip siler; yerinde isimleriniz belirir"),
        ("ucak", "Premium · Uçak Penceresi (Düğün)", "Uçak penceresinin kepengi kaldırılır; bulutların üstünde yeni yolculuğunuz başlar"),
        // Ek koleksiyon (davetiye-ek.css)
        ("deco", "İmza · Art Deco", "Siyah-şampanya altını: güneş ışınlı kapılar açılır, geometrik altın çerçeve, büyük harfli zarif başlıklar"),
        ("ege", "İmza · Ege", "Badanalı duvarda mavi ahşap kapı açılır, denize bakan kemerli pencere, uçuşan begonvil yaprakları"),
        ("kis", "İmza · Kış Masalı", "Kar küresi sallanır, kar taneleri savrulur; buz mavisi ve gümüş, buğulu oval fotoğraf"),
        ("sampanya", "İmza · Şampanya (Nişan)", "İki kadeh tokuşur, köpükler yükselir; şampanya ve pudra tonları, ışıltılı yazılar"),
        ("kagit", "İmza · Kâğıt Kesik (Nişan)", "Kat kat kesilmiş pastel kâğıt bulutlar ve kalpler aralanır; derinlikli, el yapımı görünüm"),
        ("kurdele", "İmza · Kurdele (Söz)", "Kırmızı söz kurdelesi kesilir, iki yüzük belirir; fildişi zemin, kırmızı ve altın"),
        ("cini", "İmza · Çini (Söz)", "İznik çinisi madalyon açılır; kobalt mavisi, turkuaz ve nazar boncuğu motifleri"),
        ("duvak", "İmza · Al Duvak (Kına)", "Pullu kırmızı duvak kalkar, mum ışığı parlar; altın pullar süzülür"),
        ("kinadesen", "İmza · Kına Deseni (Kına)", "Kına deseni çizgi çizgi kendiliğinden çizilir; krem zemin, kına kızılı ve bakır"),
        ("uzay", "İmza · Uzay (Sünnet)", "Geri sayımla roket fırlatılır, gezegenler döner; lacivert uzay ve neon turuncu"),
        ("karinca", "İmza · Atlıkarınca (Sünnet)", "Işıklı atlıkarınca dönmeye başlar, atlar iner kalkar; kırmızı-krem çizgiler ve altın"),
        ("neon", "İmza · Neon (Doğum günü)", "Tuğla duvarda neon tabela titreyerek yanar; gece kulübü havası, yetişkinler için"),
        ("okyanus", "İmza · Okyanus (Doğum günü)", "Deniz dibinde hazine sandığı açılır, balıklar yüzer, kabarcıklar yükselir; çocuklar için"),
        ("plak", "İmza · Plak (Düğün)", "Plak kabından kayar, döner ve iğne iner; kapak fotoğrafı albüm kapağı olur"),
        ("kitap", "İmza · Masal Kitabı (Düğün)", "Yaldızlı kitap kapağı açılır: \"Bir varmış…\"; fotoğraf sayfaya yapıştırılmış gibi"),
        ("polaroid", "İmza · Polaroid (Nişan)", "Fotoğraf makinesi flaş çakar, kapak fotoğrafı polaroid olarak çıkar ve yavaşça belirir"),
        ("vitray", "İmza · Vitray (Nişan)", "Gül pencereden renkli ışık süzülür; mücevher renkleri"),
        ("kahve", "İmza · Kız İsteme Kahvesi (Söz)", "Fincandan yükselen buhar kalbe dönüşür; bakır ve fildişi tonlar"),
        ("ferman", "İmza · Ferman (Söz)", "Altın kurdeleli parşömen rulo açılır; hat sanatı havası"),
        ("bohca", "İmza · Çeyiz Bohçası (Kına)", "Mor kadife, sırma işlemeli bohçanın dört kanadı açılır"),
        ("tepsi", "İmza · Kına Tepsisi (Kına)", "Pirinç tepsideki mumlar tek tek yanar"),
        ("kale", "İmza · Şövalye Kalesi (Sünnet)", "Kalenin asma köprüsü iner, bayraklar dalgalanır; fotoğrafsız da olur"),
        ("dino", "İmza · Dino Macerası (Sünnet)", "Dinozor yumurtası çatlar, yavru dino merhaba der; fotoğrafsız da olur"),
        ("piksel", "İmza · Retro Oyun (Doğum günü)", "8-bit oyun ekranı: PRESS START; piksel yazılar ve kalpler"),
        ("hediye", "İmza · Sürpriz Kutusu (Doğum günü)", "Hediye kutusu sallanır, kapak fırlar, konfeti patlar"),
        ("saat", "İmza · Cep Saati (Düğün)", "Antika cep saatinin kapağı açılır, akrep ve yelkovan düğün saatine döner."),
        ("fener", "İmza · Dilek Fenerleri (Düğün)", "Gece gökyüzüne yüzlerce dilek feneri yükselir; sıcak, romantik bir ışık."),
        ("bilet", "İmza · Aşk Ekspresi (Düğün)", "Vintage tren biletine kondüktör zımbası vurulur, koçan kopar, yolculuk başlar."),
        ("origami", "İmza · Origami Turna (Nişan)", "Pastel kâğıttan turna kanat çırpar, sürüsüyle birlikte gökyüzüne uçar."),
        ("kafes", "İmza · Muhabbet Kuşları (Nişan)", "Altın kafesin kapısı açılır, iki muhabbet kuşu birlikte özgürce uçar."),
        ("yildiz", "İmza · Yıldız Haritası (Nişan)", "Tanıştığınız gecenin gökyüzü; yıldızlar birleşip bir kalp çizer."),
        ("kilit", "İmza · Aşk Kilidi (Söz)", "Köprüdeki kalp kilide anahtar girer, döner ve kilit açılır."),
        ("oya", "İmza · İğne Oyası (Söz)", "Yazmanın kenarındaki renkli oyalar ilmek ilmek kendini işler."),
        ("ayna", "İmza · Gelin Aynası (Kına)", "Varaklı aynanın buğusu silinir, camda ışık parlar."),
        ("nar", "İmza · Bereket Narı (Kına)", "Nar ikiye açılır, yakut taneleri parıldayarak saçılır."),
        ("kandil", "İmza · Osmanlı Kandili (Kına)", "Pirinç kandil yanar, desenli ışık duvarlara yayılır."),
        ("cizgi", "İmza · Süper Kahraman (Sünnet)", "Çizgi roman kapağı, kahraman amblemi ve dev bir POW! patlaması."),
        ("tren", "İmza · Neşe Treni (Sünnet)", "Oyuncak tren düdüğünü çalar, isim vagonlarıyla yola çıkar."),
        ("sihir", "İmza · Sihirbaz (Doğum günü)", "Sihirli değnek dokunur, şapkadan yıldızlar ve tavşan çıkar."),
        ("dondurma", "İmza · Dondurma (Doğum günü)", "Rengârenk toplar külaha tek tek düşer, en üste kiraz konur."),
        ("maske", "İmza · Gece Kahramanı (Çocuk)", "Gece şehrinde projektör yanar, gökyüzüne kahraman maskesi ve çocuğun harfi düşer."),
        ("pelerin", "İmza · Uçan Kahraman (Çocuk)", "Pelerinli kahraman bulutların arasından süzülür ve gökyüzüne fırlar."),
        ("yildizkiz", "İmza · Yıldız Kızı (Çocuk)", "Sihirli maskeli dev yıldız döner, yıldız tozuyla patlar."),
        ("robot", "İmza · Robot Kahraman (Çocuk)", "Robot parça parça birleşir, göğüs çekirdeği yanar ve roketle havalanır."),
        ("cinsiyet", "İmza · Cinsiyet Partisi (Bebek)", "Dev soru işaretli balon patlar, pembe ve mavi konfetiler saçılır: kız mı, erkek mi?"),
        ("leylek", "İmza · Leylek (Bebek)", "Bulutların arasından gelen leylek, gagasındaki bohçayla minik misafiri getirir."),
        ("dis", "İmza · Diş Buğdayı (Bebek)", "Buğday kâsesinden minik diş zıplar; ilk dişin sevinci parıltılarla kutlanır."),
        ("mevlit", "İmza · Bebek Mevlidi (Bebek)", "Altın kemerli pencerede hilal ve yıldız; ışık yayılır, gül yaprakları süzülür."),
        ("besik", "İmza · Beşik ve Dönence (Bebek)", "Gece gökyüzünde beşik sallanır, ay ve yıldızlı dönence döner."),
        ("kep", "İmza · Kep Atma (Mezuniyet)", "Lacivert gecede üç kep birden havaya fırlar, altın konfetiler yağar."),
        ("diploma", "İmza · Diploma (Mezuniyet)", "Kırmızı kurdele çözülür, rulo diploma açılır ve mezunun adı belirir."),
        ("tahta", "İmza · Kara Tahta (Mezuniyet)", "Tebeşir kara tahtaya \"Mezun oldum!\" yazar, kep çizimi kendiliğinden belirir."),
        ("yillik", "İmza · Okul Yıllığı (Mezuniyet)", "Lacivert yıllık açılır; içinde polaroid ve arkadaş imzaları."),
        ("madalya", "İmza · Altın Madalya (Mezuniyet)", "Kurdeleye asılı altın madalya sallanır, döner ve ışıl ışıl parlar."),
        ("bayrak", "İmza · Ay Yıldızlı Bayrak (Asker)", "Mavi gökyüzünde ay yıldızlı bayrak dalgalanır: \"Vatan sana emanet\"."),
        ("kunye", "İmza · Künye (Asker)", "Çelik künyenin üzerine askerin adı harf harf basılır."),
        ("askermektup", "İmza · Asker Mektubu (Asker)", "Kırmızı beyaz kenarlı asker mektubu açılır, içinden sevgi dolu satırlar çıkar."),
        ("kamuflaj", "İmza · Kamuflaj (Asker)", "Kamuflaj desenli kapılar iki yana açılır, altın yıldızlı arma parlar."),
        ("davul", "İmza · Davul Zurna (Asker)", "Davulun tokmağı vurur, notalar uçuşur: geleneksel asker uğurlaması başlar."),
        ("makas", "İmza · Kurdele Kesimi (Açılış)", "Altın makas kırmızı kurdeleyi keser, iki yana açılır ve konfetiler yağar."),
        ("tabela", "İmza · Neon Tabela (Açılış)", "Tuğla duvardaki neon tabela cızırdayarak yanar: işletmenin adı ve \"AÇILDIK\"."),
        ("kepenk", "İmza · Kepenk Açılışı (Açılış)", "Çizgili tenteli dükkânın kepengi kalkar, ışıl ışıl vitrin ortaya çıkar."),
        ("gala", "İmza · Gala Gecesi (Kurumsal)", "Kırmızı halı, kesişen spot ışıkları ve altın çerçeveli davet kartı."),
        ("lansman", "İmza · Ürün Lansmanı (Kurumsal)", "Sahnede 3-2-1 geri sayımı, ipek örtü kalkar, ışıldayan ürün ortaya çıkar."),
    ];

    /// <summary>Ek koleksiyondaki düzenler: stilleri ayrı dosyadan (davetiye-ek.css) gelir.</summary>
    public static bool Ek(string? kod) => kod is "deco" or "ege" or "kis" or "sampanya" or "kagit" or "kurdele" or "cini" or "duvak" or "kinadesen" or "uzay" or "karinca" or "neon" or "okyanus";

    /// <summary>İkinci ek koleksiyon (davetiye-ek2.css).</summary>
    public static bool Ek2(string? kod) => kod is "plak" or "kitap" or "polaroid" or "vitray" or "kahve" or "ferman" or "bohca" or "tepsi" or "kale" or "dino" or "piksel" or "hediye";

    /// <summary>Üçüncü ek koleksiyon (davetiye-ek3.css).</summary>
    public static bool Ek3(string? kod) => kod is "saat" or "fener" or "bilet" or "origami" or "kafes" or "yildiz" or "kilit" or "oya" or "ayna" or "nar" or "kandil" or "cizgi" or "tren" or "sihir" or "dondurma";

    /// <summary>Dördüncü ek koleksiyon: süper kahramanlar (davetiye-ek4.css).</summary>
    public static bool Ek4(string? kod) => kod is "maske" or "pelerin" or "yildizkiz" or "robot";

    /// <summary>Beşinci ek koleksiyon: bebek, mezuniyet, asker uğurlama, açılış &amp; kurumsal (davetiye-ek5.css).</summary>
    public static bool Ek5(string? kod) => kod is "cinsiyet" or "leylek" or "dis" or "mevlit" or "besik" or "kep" or "diploma" or "tahta" or "yillik" or "madalya" or "bayrak" or "kunye" or "askermektup" or "kamuflaj" or "davul" or "makas" or "tabela" or "kepenk" or "gala" or "lansman";

    public static bool Var(string? kod) => Liste.Any(t => t.Kod == kod);

    /// <summary>Tam ekran, animasyon motorlu "imza" düzenleri (klasik ve kemer dışındakiler).</summary>
    public static bool Imza(string? kod) => Var(kod) && !KlasikDuzen(kod);

    /// <summary>Klasik paket düzenleri: zarf + kartlar yapısı (_DuzenKlasik); yeni olanlar davetiye-klasik.css ile süslenir.</summary>
    public static bool KlasikDuzen(string? kod) => kod is "klasik" or "kemer" || KlasikEk(kod) || KlasikYeni(kod);

    /// <summary>Yeni Klasik koleksiyon (Türk sanatları): yapay zekâ görselli kapak + açılış sahnesi, sabit zemin üstünde tam ekran bölümler (davetiye-klasik2.css, img/klasik/).</summary>
    public static bool KlasikYeni(string? kod) => kod is "tezhip" or "ebru" or "kubbe" or "hat" or "sirma" or "kilim" or "yazma" or "telkari";

    /// <summary>Yerini yeni koleksiyona bırakan eski Klasik tasarımlar: vitrinde ve tasarım seçiminde varsayılan olarak gizli; mevcut davetiyeler aynen çalışır.</summary>
    /// <summary>Görseli yenilenen yeni Klasik tasarımlar: hazır olana kadar vitrinde varsayılan gizli (yazma: kapak yeniden üretilecek).</summary>
    public static bool Hazirlaniyor(string? kod) => kod is "yazma";

    public static bool Emekli(string? kod) => kod is "klasik" or "kemer" or "cerceve" or "dantel" or "minimal" or "suluboya" or "mermer" or "monogram";

    /// <summary>Klasik paketin ek düzenleri (davetiye-klasik.css).</summary>
    public static bool KlasikEk(string? kod) => kod is "cerceve" or "dantel" or "minimal" or "suluboya" or "mermer" or "monogram";

    /// <summary>Premium paketin 16 özel düzeni: her biri sitede başka hiçbir tasarımda olmayan bir deneyim (davetiye-premium.css/.js, davetiye-premium2.css).</summary>
    public static bool PremiumDuzen(string? kod) => kod is "hikaye" or "sinema" or "derinlik" or "harita" or "nabiz" or "video" or "mozaik" or "karanlikoda" || PremiumIkinci(kod);

    /// <summary>Premium ikinci koleksiyon (davetiye-premium2.css).</summary>
    public static bool PremiumIkinci(string? kod) => kod is "arama" or "mesaj" or "bugu" or "yapboz" or "gungece" or "salla" or "ufle" or "kazi" or "calan" or "isik" or "kumsal" or "ucak";

    /// <summary>Açılışı kendi deneyimiyle biten premium düzenler: perde, deneyim bitince davetiye-premium.js tarafından kaldırılır.</summary>
    public static bool PremiumAcilis(string? kod) => kod is "hikaye" or "nabiz" or "mozaik" or "karanlikoda" || (PremiumIkinci(kod) && kod != "gungece");

    /// <summary>Açılışında canlı illüstrasyonlu sahne oynayan düzenler (kamera gökyüzüne kayar, isimler sahnede belirir).</summary>
    public static bool Sahneli(string? kod) => kod is "araba" or "balon" or "bogaz";

    /// <summary>Kameranın durduğu sahne yüksekliği (400 birim genişlikli çizimde, üstten).</summary>
    public static int SahneUst(string? kod) => kod switch
    {
        "araba" => 300, "balon" => 380, "bogaz" => 240,
        _ => 0
    };

    /// <summary>Tasarımın satıldığı paket: "klasik", "premium" ya da "imza" (diğer tüm düzenler).</summary>
    public static string Paket(string? kod) => string.IsNullOrEmpty(kod) || KlasikDuzen(kod) ? "klasik" : PremiumDuzen(kod) ? "premium" : "imza";

    public static string PaketAdi(string paket) => paket switch { "premium" => "Premium", "imza" => "İmza", _ => "Klasik" };

    /// <summary>İmza düzenleri kendi renk paletiyle gelir; tarayıcı çubuğu rengi.</summary>
    public static string? Renk(string? kod) => kod switch
    {
        "tezhip" => "#f1e9d6", "ebru" => "#f6efe4", "kubbe" => "#ece4d8", "hat" => "#efe6d2", "sirma" => "#3a0c12", "kilim" => "#ede4d3", "yazma" => "#ece8df", "telkari" => "#0f2d20",
        "hikaye" => "#0c0a09", "sinema" => "#050505", "derinlik" => "#efe8dc", "harita" => "#f3ecdf", "nabiz" => "#14040a", "video" => "#0a0a0a", "mozaik" => "#101018", "karanlikoda" => "#120203",
        "arama" => "#0b0b0f", "mesaj" => "#efe7dc", "bugu" => "#cfd8dc", "yapboz" => "#1a1613", "gungece" => "#1b1030", "salla" => "#120c04", "ufle" => "#1c1030", "kazi" => "#fbf3e6", "calan" => "#121014", "isik" => "#050403", "kumsal" => "#e9dcc6", "ucak" => "#d9dde2",
        "gece" => "#0b1430", "botanik" => "#f4f1e8", "editoryal" => "#f2efe9", "lale" => "#3b0d18", "mektup" => "#e9dcc3", "masal" => "#fff4e8", "yuzuk" => "#fbf3ee", "sehzade" => "#0f2259", "parti" => "#1f1236", "araba" => "#1d2754", "balon" => "#2a3a78", "bogaz" => "#040922",
        "deco" => "#0d0c0a", "ege" => "#f6f3ec", "kis" => "#e9f0f7", "sampanya" => "#f7ede4", "kagit" => "#fbeee6", "kurdele" => "#fbf6ee", "cini" => "#f5f8fc", "duvak" => "#3a0710", "kinadesen" => "#f6eadb", "uzay" => "#0b0a2a", "karinca" => "#fdf4e3", "neon" => "#120d14", "okyanus" => "#0b4f6c",
        "plak" => "#f3ece1", "kitap" => "#f5efe1", "polaroid" => "#f4f1ea", "vitray" => "#f7f4ee", "kahve" => "#f6efe6", "ferman" => "#efe3c8", "bohca" => "#2c0f3d", "tepsi" => "#f8f1e4", "kale" => "#eaf3fb", "dino" => "#f4f8e8", "piksel" => "#1a1033", "hediye" => "#fff6f8", "saat" => "#f4efe6", "fener" => "#fbf3ea", "bilet" => "#f1ece0", "origami" => "#faf1ef", "kafes" => "#f1f3ea", "yildiz" => "#f2f0ea", "kilit" => "#f7eeec", "oya" => "#f6f1e7", "ayna" => "#f7efe8", "nar" => "#f8efe6", "kandil" => "#f2efe6", "cizgi" => "#fff8e6", "tren" => "#eef6ff", "sihir" => "#f4f0fa", "dondurma" => "#fff5f7", "maske" => "#eef1f8", "pelerin" => "#eef5ff", "yildizkiz" => "#fbf1fa", "robot" => "#eef6f8", "cinsiyet" => "#fff7f4", "leylek" => "#f3f8fd", "dis" => "#fffaf0", "mevlit" => "#f3f1e8", "besik" => "#f6f2fb", "kep" => "#f1f2f8", "diploma" => "#f7f1e3", "tahta" => "#eef3ef", "yillik" => "#f5f2ea", "madalya" => "#f8f2ec", "bayrak" => "#f6f3f2", "kunye" => "#eef0f2", "askermektup" => "#f6f1e3", "kamuflaj" => "#f1f2ea", "davul" => "#fbf3ea", "makas" => "#fbf7ef", "tabela" => "#f6f2f4", "kepenk" => "#fbf5ec", "gala" => "#f5f2ec", "lansman" => "#f2f3f9", _ => null
    };
}

/// <summary>Uygulamayla gelen, telifsiz hazır müzikler (wwwroot/muzik).</summary>
public static class HazirMuzikler
{
    public static readonly IReadOnlyList<(string Kod, string Ad, string Yol)> Liste =
    [
        ("muzik-kutusu", "Müzik kutusu (vals)", "/muzik/muzik-kutusu.mp3"),
        ("romantik-piyano", "Romantik piyano", "/muzik/romantik-piyano.mp3"),
        ("kanon", "Kanon (Pachelbel) · klasik düğün", "/muzik/kanon.mp3"),
        ("kina-gecesi", "Kına gecesi (hicaz · ud & def)", "/muzik/kina-gecesi.mp3"),
        ("neseli-kutlama", "Neşeli kutlama · sünnet & doğum günü", "/muzik/neseli-kutlama.mp3")
    ];

    public static string? Yol(string? kod) => Liste.FirstOrDefault(m => m.Kod == kod).Yol;
    public static string? Kod(string? yol) => Liste.FirstOrDefault(m => m.Yol == yol).Kod;
}

/// <summary>Panelde davetiye düzenleme formu.</summary>
public class DavetiyeFormu
{
    [Display(Name = "Bağlantı adı"), StringLength(60)]
    public string Kod { get; set; } = "";
    public bool Yayinda { get; set; }

    public string Tur { get; set; } = "dugun";
    [Display(Name = "Üst başlık"), Required(ErrorMessage = "Boş olamaz."), StringLength(60)]
    public string UstBaslik { get; set; } = "";
    [Display(Name = "Birinci isim"), Required(ErrorMessage = "En az bir isim yazın."), StringLength(40)]
    public string Isim1 { get; set; } = "";
    [Display(Name = "İkinci isim"), StringLength(40)]
    public string Isim2 { get; set; } = "";
    [Display(Name = "Davet metni"), StringLength(600)]
    public string DavetMetni { get; set; } = "";
    [Display(Name = "Aile bilgisi"), StringLength(300)]
    public string AileMetni { get; set; } = "";
    [Display(Name = "Kapanış metni"), StringLength(200)]
    public string KapanisMetni { get; set; } = "";

    [Display(Name = "Tarih ve saat"), Required(ErrorMessage = "Tarih ve saati seçin.")]
    public DateTime? Tarih { get; set; }
    [Display(Name = "Mekân adı"), StringLength(80)]
    public string MekanAdi { get; set; } = "";
    [Display(Name = "Adres"), StringLength(250)]
    public string Adres { get; set; } = "";
    [Display(Name = "Google Haritalar bağlantısı"), StringLength(500)]
    public string HaritaBaglantisi { get; set; } = "";
    public List<ProgramMaddesi> Program { get; set; } = [];

    public bool EkEtkinlikAcik { get; set; }
    [Display(Name = "Etkinlik adı"), StringLength(60)]
    public string EkEtkinlikBaslik { get; set; } = "";
    [Display(Name = "Tarih ve saat")]
    public DateTime? EkEtkinlikTarih { get; set; }
    [Display(Name = "Mekân adı"), StringLength(80)]
    public string EkEtkinlikMekan { get; set; } = "";
    [Display(Name = "Adres"), StringLength(250)]
    public string EkEtkinlikAdres { get; set; } = "";
    [Display(Name = "Google Haritalar bağlantısı"), StringLength(500)]
    public string EkEtkinlikHarita { get; set; } = "";

    [Display(Name = "Yazı değişiklikleri"), StringLength(3000)]
    public string YaziDegisiklikleri { get; set; } = "";

    public string Tema { get; set; } = "altin";
    public string Stil { get; set; } = "klasik";
    public bool AlbumAcik { get; set; }
    /// <summary>"" müzik yok, hazır müzik kodu ya da "ozel" (yüklenen dosya).</summary>
    public string HazirMuzik { get; set; } = "";

    [Display(Name = "Hikâye kareleri"), StringLength(600)]
    public string HikayeMetni { get; set; } = "";
    [Display(Name = "Şehirler"), StringLength(80)]
    public string Sehirler { get; set; } = "";

    [Display(Name = "Hediye metni"), StringLength(300)]
    public string HediyeMetni { get; set; } = "";
    [Display(Name = "IBAN"), StringLength(40)]
    public string Iban { get; set; } = "";
    [Display(Name = "Hesap sahibi"), StringLength(80)]
    public string IbanSahibi { get; set; } = "";

    public bool LcvAcik { get; set; } = true;
    [Display(Name = "Son yanıt tarihi")]
    public DateTime? LcvSonTarih { get; set; }
    [Display(Name = "Bir yanıtta en fazla kişi"), Range(1, 20, ErrorMessage = "1 ile 20 arasında olmalı.")]
    public int AzamiKisi { get; set; } = 5;
    [Display(Name = "LCV notu"), StringLength(200)]
    public string LcvNotu { get; set; } = "";

    [Display(Name = "Müşteri notu"), StringLength(1000)]
    public string MusteriNotu { get; set; } = "";
    [Display(Name = "Müşteri telefonu"), StringLength(24)]
    public string MusteriTelefon { get; set; } = "";
    [Display(Name = "Ücret (₺)"), Range(0, 10_000_000, ErrorMessage = "0 ile 10.000.000 arasında olmalı.")]
    public int? Ucret { get; set; }
    [Display(Name = "Ödenen (₺)"), Range(0, 10_000_000, ErrorMessage = "0 ile 10.000.000 arasında olmalı.")]
    public int? Odenen { get; set; }
}

/// <summary>Davetiye şablonu: hangi bilgilerin isteneceği ve formda hangi alanların görüneceği, varsayılan metinler.</summary>
public class Sablon
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "dugun";
    public string Tema { get; set; } = "altin";
    public string Stil { get; set; } = "klasik";

    /// <summary>Formda ve bilgi isteme metninde isimlerin adı. İkinci etiket boşsa tek isim sorulur.</summary>
    public string Isim1Etiket { get; set; } = "Gelin";
    public string Isim2Etiket { get; set; } = "Damat";

    public string UstBaslik { get; set; } = "";
    public string DavetMetni { get; set; } = "";
    public string KapanisMetni { get; set; } = "";

    // Formda görünecek isteğe bağlı bölümler
    public bool AileMetni { get; set; } = true;
    public bool Program { get; set; } = true;
    public bool HaritaBaglantisi { get; set; } = true;
    public bool Kapak { get; set; } = true;
    public bool Galeri { get; set; } = true;
    public bool Muzik { get; set; } = true;
    public bool Lcv { get; set; } = true;
    public bool Hediye { get; set; }
    public bool Album { get; set; }

    public int AzamiKisi { get; set; } = 5;
    public string LcvNotu { get; set; } = "";

    /// <summary>Müşteriye gönderilen "şu bilgileri gönderin" mesajı.</summary>
    public string BilgiMetni { get; set; } = "";
    public int Sira { get; set; }

    public bool CiftIsim => !string.IsNullOrWhiteSpace(Isim2Etiket);
}

public class SablonFormu
{
    [Display(Name = "Şablon adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(60)]
    public string Ad { get; set; } = "";
    public string Tur { get; set; } = "dugun";
    public string Tema { get; set; } = "altin";
    public string Stil { get; set; } = "klasik";
    [Display(Name = "Birinci isim etiketi"), Required(ErrorMessage = "Boş olamaz."), StringLength(40)]
    public string Isim1Etiket { get; set; } = "";
    [Display(Name = "İkinci isim etiketi"), StringLength(40)]
    public string Isim2Etiket { get; set; } = "";
    [Display(Name = "Üst başlık"), Required(ErrorMessage = "Boş olamaz."), StringLength(60)]
    public string UstBaslik { get; set; } = "";
    [Display(Name = "Davet metni"), StringLength(600)]
    public string DavetMetni { get; set; } = "";
    [Display(Name = "Kapanış metni"), StringLength(200)]
    public string KapanisMetni { get; set; } = "";
    public bool AileMetni { get; set; }
    public bool Program { get; set; }
    public bool HaritaBaglantisi { get; set; }
    public bool Kapak { get; set; }
    public bool Galeri { get; set; }
    public bool Muzik { get; set; }
    public bool Lcv { get; set; }
    public bool Hediye { get; set; }
    public bool Album { get; set; }
    [Display(Name = "Bir yanıtta en fazla kişi"), Range(1, 20, ErrorMessage = "1 ile 20 arasında olmalı.")]
    public int AzamiKisi { get; set; } = 5;
    [Display(Name = "LCV notu"), StringLength(200)]
    public string LcvNotu { get; set; } = "";
    [Display(Name = "Bilgi isteme metni"), StringLength(3000)]
    public string BilgiMetni { get; set; } = "";
}
