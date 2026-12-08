using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>
/// Google'da "online düğün davetiyesi", "dijital nişan davetiyesi" gibi aramalar için hazır sayfalar.
/// Her biri tek bir arama niyetine odaklanır; panelden düzenlenebilir ya da yayından kaldırılabilir.
/// </summary>
public static class SeoSayfalari
{
    private const string OrtakOzellikler =
        "## Davetiyenizde neler var?\n" +
        "- **Müzikli açılış:** Davetiye, seçtiğiniz şarkıyla ve animasyonla açılır.\n" +
        "- **Geri sayım:** Misafirleriniz büyük güne kaç gün kaldığını görür.\n" +
        "- **Konum ve yol tarifi:** Tek dokunuşla haritada açılır.\n" +
        "- **Katılım (LCV) takibi:** Kimin geleceğini, kaç kişi olacağını tek ekranda görürsünüz.\n" +
        "- **Anı albümü:** Misafirler çektikleri fotoğrafları davetiyeye yükler.\n" +
        "- **Takvime ekle:** Misafirleriniz tarihi unutmaz.\n\n";

    private const string NasilCalisir =
        "## Nasıl sipariş verilir?\n" +
        "1. Tasarımlardan beğendiğinizi seçin.\n" +
        "2. İsimleri, tarihi, mekânı ve şarkınızı bize iletin.\n" +
        "3. Davetiyeniz genellikle aynı gün hazır; size özel linki WhatsApp'tan paylaşın.\n\n";

    public static List<SiteSayfa> Liste() =>
    [
        Sayfa(10, "Online Düğün Davetiyesi", "online-dugun-davetiyesi", "Dijital düğün davetiyesi",
            "Müzikli, animasyonlu online düğün davetiyesi. WhatsApp'tan paylaşın; katılım yanıtları, konum ve anı albümü tek linkte.",
            "Düğününüz için kâğıt davetiye bastırmak, dağıtmak ve kimin geleceğini tek tek sormak artık gerekmiyor. **Online düğün davetiyesi** ile misafirlerinize tek bir link gönderirsiniz; davetiye telefonda müzikle ve animasyonla açılır.\n\n" +
            OrtakOzellikler +
            "## Neden dijital düğün davetiyesi?\n" +
            "- Baskı ve kargo derdi yok, aynı gün hazır.\n" +
            "- Değişiklik olursa (saat, mekân) link aynı kalır, bilgi anında güncellenir.\n" +
            "- Uzaktaki akrabalarınıza da saniyeler içinde ulaşır.\n\n" +
            NasilCalisir +
            "[Örnek düğün davetiyesini açın](/ornek-araba) ve nasıl göründüğünü kendiniz deneyin."),

        Sayfa(11, "Online Nişan Davetiyesi", "online-nisan-davetiyesi", "Dijital nişan davetiyesi",
            "Şık, müzikli online nişan davetiyesi. Linki WhatsApp'tan paylaşın, katılımı tek ekrandan takip edin.",
            "Nişan, ailelerin bir araya geldiği ilk büyük gün. **Online nişan davetiyesi** ile davetinizi zarif bir tasarım, sevdiğiniz bir şarkı ve canlı bir geri sayımla duyurun.\n\n" +
            OrtakOzellikler + NasilCalisir +
            "[Örnek nişan davetiyesini açın](/ornek-nisan)."),

        Sayfa(12, "Online Kına Davetiyesi", "online-kina-davetiyesi", "Dijital kına gecesi davetiyesi",
            "Kına gecesi için müzikli, animasyonlu online davetiye. Konum, saat ve katılım bilgisi tek linkte.",
            "Kına gecesinin sıcaklığını davetiyeye de taşıyın. **Online kına davetiyesi** kırmızı ve altın tonlarındaki tasarımlarla, müzikli bir açılışla misafirlerinizi şimdiden geceye hazırlar.\n\n" +
            OrtakOzellikler + NasilCalisir +
            "[Örnek kına davetiyesini açın](/ornek-kina)."),

        Sayfa(13, "Online Sünnet Davetiyesi", "online-sunnet-davetiyesi", "Dijital sünnet düğünü davetiyesi",
            "Şehzadeniz için müzikli, animasyonlu online sünnet davetiyesi. WhatsApp'tan paylaşın, katılımı takip edin.",
            "Şehzadenizin büyük günü için taçlı, renkli ve eğlenceli bir davetiye. **Online sünnet davetiyesi** ile mevlit ve sünnet düğünü programını, mekânı ve saati tek linkte paylaşın.\n\n" +
            OrtakOzellikler + NasilCalisir +
            "[Örnek sünnet davetiyesini açın](/ornek-sunnet)."),

        Sayfa(14, "Online Doğum Günü Davetiyesi", "online-dogum-gunu-davetiyesi", "Dijital doğum günü davetiyesi",
            "Çocuk ve yetişkin doğum günleri için müzikli online davetiye. Linki paylaşın, kimlerin geleceğini görün.",
            "Doğum günü partiniz için eğlenceli, fotoğraflı ve müzikli bir davetiye. **Online doğum günü davetiyesi** ile davetlilerinizi bir link ile çağırın; kaç kişinin geleceğini önceden bilin.\n\n" +
            OrtakOzellikler + NasilCalisir +
            "[Örnek doğum günü davetiyesini açın](/ornek-dogumgunu).")
    ];

    private static SiteSayfa Sayfa(int sira, string baslik, string kod, string ust, string ozet, string icerik) => new()
    {
        Sira = sira, Baslik = baslik, Kod = kod, UstBaslik = ust, Ozet = ozet, Icerik = icerik,
        Yayinda = true, UstMenude = false, AltBilgide = true, IletisimKutusu = true, PaketlerGoster = true
    };
}
