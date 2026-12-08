using DavetiyeWeb.Models;

namespace DavetiyeWeb.Services;

/// <summary>
/// KVKK aydınlatma metni ve gizlilik/çerez politikası. Ek sayfa olarak gelir, panelden düzenlenebilir.
/// {veri-sorumlusu}, {adres}, {eposta}, {site}, {tarih} yer tutucuları Site içeriği → Genel → Yasal bilgiler'den doldurulur.
/// </summary>
public static class YasalSayfalar
{
    public const string KvkkKod = "kvkk";
    public const string GizlilikKod = "gizlilik";

    public static List<SiteSayfa> Liste() =>
    [
        new()
        {
            Sira = 90, Baslik = "KVKK Aydınlatma Metni", Kod = KvkkKod, UstBaslik = "Kişisel verileriniz",
            Ozet = "6698 sayılı Kişisel Verilerin Korunması Kanunu kapsamında kişisel verilerinizin nasıl işlendiğini açıklıyoruz.",
            Yayinda = true, AltBilgide = true,
            Icerik = """
                Bu metin, **{site}** (online davetiye hizmeti) üzerinden işlenen kişisel veriler hakkında, 6698 sayılı Kişisel Verilerin Korunması Kanunu'nun (“KVKK”) 10. maddesi uyarınca sizi bilgilendirmek için hazırlanmıştır.

                ## 1. Veri sorumlusu
                - **Veri sorumlusu:** {veri-sorumlusu}
                - **Adres:** {adres}
                - **E-posta:** {eposta}

                ## 2. Hangi kişisel verileri işliyoruz?
                ### Bilgi talebi gönderenler
                - Ad soyad, telefon numarası, isteğe bağlı e-posta adresi
                - Davet türü, etkinlik tarihi ve mesajınızda paylaştığınız bilgiler
                - Talebin gönderildiği sayfa ve zaman

                ### Davetiye yaptıran müşteriler
                - Davetiyede yer alan isimler, etkinlik tarihi, saati, mekân ve adres bilgileri
                - Davetiyeye eklenen fotoğraflar, müzik ve metinler
                - İsteğe bağlı olarak hediye/IBAN bilgisi

                ### Davetiyeyi açan misafirler
                - Katılım (LCV) yanıtında yazılan ad soyad, kişi sayısı ve not
                - Anı albümüne yüklenen fotoğraflar

                ### Tüm ziyaretçiler
                - IP adresi, tarayıcı bilgisi ve sunucu kayıtları (güvenlik ve hata takibi için)

                ## 3. Hangi amaçlarla işliyoruz?
                - Bilgi taleplerine dönüş yapmak, teklif ve sipariş sürecini yürütmek
                - Davetiyeyi hazırlamak, yayınlamak ve misafir yanıtlarını davetiye sahibine sunmak
                - Hizmetin güvenliğini sağlamak, kötüye kullanımı ve spam'i önlemek
                - Yasal yükümlülükleri yerine getirmek

                ## 4. Hukuki sebepler
                Kişisel verileriniz KVKK m.5/2 kapsamında; **(c)** bir sözleşmenin kurulması veya ifasıyla doğrudan ilgili olması, **(ç)** hukuki yükümlülüğün yerine getirilmesi ve **(f)** temel hak ve özgürlüklerinize zarar vermemek kaydıyla meşru menfaatimiz için zorunlu olması sebeplerine dayanılarak işlenir. Misafirlerin davetiyeye kendi istekleriyle yazdığı yanıtlar ve yüklediği fotoğraflar, davetiye hizmetinin sunulması için işlenir.

                ## 5. Kişisel veriler kimlere aktarılır?
                - **Davetiye sahibi:** Misafirlerin LCV yanıtları ve anı albümü fotoğrafları yalnızca ilgili davetiyenin sahibine gösterilir.
                - **Hizmet sağlayıcılar:** Sitenin barındırıldığı sunucu (hosting) hizmeti sağlayıcısı.
                - **Yetkili kurumlar:** Kanunen talep edilmesi hâlinde yetkili kamu kurum ve kuruluşları.

                WhatsApp düğmesine bastığınızda yazışma WhatsApp (Meta Platforms) üzerinden, sizin başlatmanızla gerçekleşir; bu yazışmalar WhatsApp'ın kendi gizlilik koşullarına tabidir. Kişisel verileriniz pazarlama amacıyla üçüncü kişilere satılmaz veya kiralanmaz.

                ## 6. Toplama yöntemi
                Verileriniz; sitedeki formlar, davetiye bilgileri için bize ilettiğiniz mesajlar, davetiyedeki katılım ve fotoğraf yükleme alanları ile sunucu kayıtları aracılığıyla, elektronik ortamda toplanır.

                ## 7. Ne kadar süre saklıyoruz?
                - **Davetiye, misafir yanıtları ve fotoğraflar:** Davetiyenin yayın süresi dolduğunda otomatik olarak silinir.
                - **Bilgi talepleri:** En fazla 2 yıl saklanır, sonra silinir.
                - **Sunucu kayıtları:** Güvenlik amacıyla sınırlı süre tutulur.

                ## 8. Haklarınız (KVKK m.11)
                Veri sorumlusuna başvurarak kişisel verilerinizin;
                - işlenip işlenmediğini öğrenme, işlenmişse bilgi talep etme,
                - işlenme amacını ve amacına uygun kullanılıp kullanılmadığını öğrenme,
                - yurt içinde veya yurt dışında aktarıldığı üçüncü kişileri bilme,
                - eksik veya yanlış işlenmişse düzeltilmesini, KVKK m.7 şartlarıyla silinmesini veya yok edilmesini isteme ve bu işlemlerin aktarıldığı üçüncü kişilere bildirilmesini isteme,
                - münhasıran otomatik sistemlerle analiz edilmesi sonucu aleyhinize bir sonuç çıkmasına itiraz etme,
                - kanuna aykırı işlenmesi sebebiyle zarara uğramanız hâlinde zararın giderilmesini talep etme

                haklarına sahipsiniz.

                ## 9. Başvuru
                Taleplerinizi **{eposta}** adresine e-posta ile veya **{adres}** adresine yazılı olarak iletebilirsiniz. Başvurunuz en geç 30 gün içinde ücretsiz sonuçlandırılır.

                *Son güncelleme: {tarih}*
                """
        },
        new()
        {
            Sira = 91, Baslik = "Gizlilik ve Çerez Politikası", Kod = GizlilikKod, UstBaslik = "Gizlilik",
            Ozet = "Sitemizde hangi çerezlerin kullanıldığını ve gizliliğinizi nasıl koruduğumuzu açıklıyoruz.",
            Yayinda = true, AltBilgide = true,
            Icerik = """
                **{site}** olarak gizliliğinize önem veriyoruz. Bu sayfa, sitemizi ve davetiyeleri kullanırken hangi bilgilerin tutulduğunu ve çerezleri nasıl kullandığımızı açıklar. Kişisel verilerin işlenmesine ilişkin ayrıntılar için [KVKK Aydınlatma Metni](/sayfa/kvkk)'ni inceleyebilirsiniz.

                ## Reklam ve takip yok
                Sitemizde **reklam, sosyal medya takip pikseli veya analiz (istatistik) çerezi kullanılmaz.** Ziyaretleriniz üçüncü taraf reklam şirketleriyle paylaşılmaz.

                ## Kullandığımız çerezler
                Yalnızca sitenin çalışması için **zorunlu** çerezler kullanılır; bu çerezler için ayrıca onay gerekmez.
                - **Form güvenlik çerezi:** Bilgi al ve katılım formlarının başka sitelerden kötüye kullanılmasını önler. Oturum boyunca geçerlidir.
                - **Yönetim paneli oturum çerezi:** Yalnızca panele giriş yapan yöneticiler için kullanılır.

                ## Tarayıcıda saklanan bilgiler
                Davetiyede verdiğiniz katılım yanıtını sonradan düzenleyebilmeniz için tarayıcınızda küçük bir kayıt tutulabilir. Bu bilgi cihazınızda kalır; tarayıcı verilerini silerek kaldırabilirsiniz.

                ## Davetiyelerin gizliliği
                - Davetiyeler arama motorlarına kapalıdır; yalnızca linki bilenler açabilir.
                - Misafir yanıtlarını ve anı albümünü yalnızca davetiye sahibi görür.
                - Davetiyenin süresi dolduğunda içerik, yanıtlar ve fotoğraflar otomatik olarak silinir.

                ## Güvenlik
                Siteye bağlantılar şifreli (HTTPS) yapılır. Yüklenen fotoğraflar yalnızca izin verilen biçimlerde kabul edilir. Formlar spam ve kötüye kullanıma karşı korunur.

                ## Çerezleri nasıl kontrol edersiniz?
                Tarayıcınızın ayarlarından çerezleri silebilir veya engelleyebilirsiniz. Zorunlu çerezleri engellemeniz hâlinde formlar çalışmayabilir.

                ## İletişim
                Gizlilikle ilgili sorularınız için: **{eposta}**

                *Son güncelleme: {tarih}*
                """
        }
    ];
}
