namespace DavetiyeWeb.Services;

/// <summary>Bir davet türünün sözler sayfası: /davetiye-sozleri/{Slug}. Tur = /olustur?tur= kodu.</summary>
public sealed record SozSayfasi(string Slug, string Tur, string Ad, string Giris, string Ipucu,
    IReadOnlyList<(string Grup, string[] Sozler)> Gruplar, IReadOnlyList<(string Soru, string Cevap)> Sss)
{
    public string Baslik => $"{Ad} Davetiyesi Sözleri";
    public int Sayi => Gruplar.Sum(g => g.Sozler.Length);
}

/// <summary>
/// Davetiye sözleri içerik merkezi (SEO 2. aşama). Metinler bu proje için yazıldı; değiştirmek için bu dosyayı düzenleyin.
/// Her söz "Bu sözle oluştur" ile /olustur?tur=..&amp;soz=.. adresine taşınır (davet metni hazır gelir).
/// </summary>
public static class DavetiyeSozleri
{
    public static SozSayfasi? Bul(string? slug) => Liste.FirstOrDefault(s => s.Slug == slug?.ToLowerInvariant());

    public static readonly IReadOnlyList<SozSayfasi> Liste =
    [
        new("dugun", "dugun", "Düğün",
            "Düğün davetiyesinin ilk cümlesi, misafirin gününüzü nasıl hatırlayacağını belirler. Aşağıda resmi, modern, kısa, romantik ve dini düğün davetiyesi sözlerini bir araya getirdik; beğendiğinizi kopyalayın ya da tek dokunuşla online davetiyenize ekleyin.",
            "İsimleri, tarihi ve mekânı davetiyenin kendi alanlarına yazın; söz kısmında yalnızca duygunuzu anlatın. İki üç cümle, telefonda okunması en rahat uzunluktur.",
            [
                ("Resmi ve klasik", [
                    "Hayatımızın en anlamlı gününde, mutluluğumuzu paylaşmak üzere sizleri de aramızda görmekten onur duyarız.",
                    "Ailelerimizin hayır duaları ve sevdiklerimizin varlığıyla bir ömür boyu sürecek yolculuğumuza başlıyoruz. Düğün törenimize teşriflerinizi rica ederiz.",
                    "Evlilik yolunda attığımız bu ilk adımda, sevincimize ortak olmanızı diliyoruz.",
                    "İki ailenin bir araya geldiği bu güzel günde, düğünümüzü sizlerle taçlandırmak isteriz.",
                    "Birlikte geçireceğimiz ömrün ilk gününde sizleri de yanımızda görmek bizim için en büyük mutluluk olacaktır.",
                    "Kıymetli varlığınızla düğünümüzü şereflendirmenizi arz ederiz."
                ]),
                ("Modern ve samimi", [
                    "Uzun lafın kısası: evleniyoruz! Bu güzel günü sizinle kutlamadan olmaz.",
                    "Bir kahveyle başlayan hikâyemiz, sizin de olduğunuz bir düğünle devam ediyor.",
                    "Hayatımızın en güzel partisini veriyoruz ve sizin dans pistinde olmanızı istiyoruz.",
                    "Sonunda resmileştiriyoruz! Bu mutlu günde sizi aramızda görmek istiyoruz.",
                    "Aynı şarkıyı sevdik, aynı yolda yürüdük; şimdi aynı soyadını taşımaya hazırız. Gelin, birlikte kutlayalım.",
                    "Evet dedik, şimdi sıra sizde: düğünümüze gelir misiniz?"
                ]),
                ("Kısa sözler", [
                    "Bir ömre ilk adım. Sizi de bekliyoruz.",
                    "Evleniyoruz; sevincimizi paylaşmaya davetlisiniz.",
                    "En güzel günümüzde, en sevdiklerimizle.",
                    "İki kalp, bir yol. Düğünümüze bekleriz.",
                    "Mutluluğumuz sizinle tamamlanacak.",
                    "Bu masal sizinle güzel."
                ]),
                ("Romantik ve şiirsel", [
                    "Gözlerimiz aynı ufka baktığından beri her gün biraz daha bizdik. Şimdi bu sevgiyi bir ömre dönüştürüyoruz.",
                    "Seninle başlayan her sabah bir bahar gibiydi; şimdi bütün mevsimleri birlikte yaşamaya söz veriyoruz.",
                    "Kalbimizin aynı ritimle attığı bu yolculukta, en güzel durağımıza sizinle varmak istiyoruz.",
                    "Yıldızlar şahit oldu sevdamıza; şimdi sevdiklerimiz şahit olsun.",
                    "Bir bakışla başladı, bir ömürle sürecek. Hikâyemizin en güzel sayfasında siz de olun.",
                    "Aşk, birlikte aynı yöne bakmaktır derler; biz o yöne ömür boyu yürümeye karar verdik."
                ]),
                ("Dini ve geleneksel", [
                    "Allah'ın izni, Peygamber Efendimizin kavli ve ailelerimizin rızasıyla hayatımızı birleştiriyoruz. Mutlu günümüzde sizleri aramızda görmek isteriz.",
                    "Rabbimizin takdiri ve büyüklerimizin duasıyla kurduğumuz yuvamızın ilk gününde, dualarınızla yanımızda olmanızı dileriz.",
                    "Hayırlı bir yuvaya adım atarken dualarınızı ve güzel varlığınızı esirgemeyin.",
                    "Büyüklerimizin izni ve sevdiklerimizin hayır duasıyla evleniyoruz. Düğünümüze şeref vermenizi rica ederiz.",
                    "Bir yastıkta kocamak dileğiyle başladığımız bu yolda, sizleri de aramızda görmekten mutluluk duyarız.",
                    "Mutluluğumuzun bereketi, sevdiklerimizin duasındadır. Düğünümüzde sizleri bekliyoruz."
                ])
            ],
            [
                ("Düğün davetiyesine ne yazılır?", "Çiftin isimleri, tarih ve saat, mekân ve adres, ailelerin isimleri ve kısa bir davet sözü. Online davetiyede konum, takvime ekleme ve katılım yanıtı da tek linkte yer alır."),
                ("Düğün davetiyesi sözü ne kadar uzun olmalı?", "Telefonda rahat okunması için 1–3 cümle idealdir. Uzun metinler yerine samimi tek bir cümle daha akılda kalır."),
                ("Bu sözleri kullanabilir miyim?", "Evet, sayfadaki tüm sözleri kopyalayıp kendi davetiyenizde ücretsiz kullanabilirsiniz.")
            ]),

        new("nisan", "nisan", "Nişan",
            "Nişan davetiyesi, düğün yolculuğunun ilk resmi adımını sevdiklerinize duyurur. Klasik, modern, kısa, romantik ve aile ağzından yazılmış nişan davetiyesi sözlerini aşağıda bulabilirsiniz.",
            "Nişan davetiyesinde ailelerin adını anmak gelenekseldir; aile isimlerini davetiyenin aile alanına yazıp sözü kısa tutun.",
            [
                ("Klasik", [
                    "Hayatımızı birleştirme yolundaki ilk adımımızda sizleri de yanımızda görmek istiyoruz.",
                    "Ailelerimizin izni ve sevgisiyle nişanlanıyoruz. Bu mutlu günümüzde aramızda olmanızı rica ederiz.",
                    "Bir ömre uzanan yolun ilk durağında, sevincimizi sizinle paylaşmak isteriz.",
                    "Yüzüklerimizin takılacağı bu anlamlı günde, varlığınızla bizi mutlu etmenizi dileriz.",
                    "Sevdiklerimizin şahitliğinde nişanlanıyoruz; sizi de aramızda görmekten onur duyarız.",
                    "İki ailenin kaynaştığı bu güzel akşamda nişan törenimize teşriflerinizi bekleriz."
                ]),
                ("Modern", [
                    "Evet dedi! Şimdi bunu sizinle kutlama zamanı.",
                    "Yüzükler hazır, kalplerimiz daha da hazır. Nişanımıza bekleriz!",
                    "Resmi olarak bir adım daha yaklaştık. Bu sevince ortak olur musunuz?",
                    "Hikâyemizin yeni bölümü başlıyor: nişanlanıyoruz!",
                    "Bir yüzük, iki kalp ve sizin de olduğunuz unutulmaz bir akşam.",
                    "Sözümüzü verdik, sıra yüzüklerde. Gelin, birlikte kutlayalım."
                ]),
                ("Kısa", [
                    "Nişanlanıyoruz; sizi de bekleriz.",
                    "Bir ömre ilk söz.",
                    "Yüzüklerimiz sizin şahitliğinizde takılsın.",
                    "Mutluluğumuza ortak olun.",
                    "İlk adım, en sevdiklerimizle.",
                    "Bu akşam biraz daha biziz."
                ]),
                ("Romantik", [
                    "Kalbimizin söz verdiği gün, yüzüklerimiz de konuşsun istedik.",
                    "Bir bakışla başlayan sevgimiz, bu akşam bir yüzükle mühürleniyor.",
                    "Seninle her şey daha güzel; bu güzelliği sevdiklerimizle paylaşmak istiyoruz.",
                    "Parmağımızdaki yüzük, kalbimizdeki sözün en güzel hatırası olacak.",
                    "Aynı yıldıza baktığımız günden bu yana bir ömrü birlikte hayal ettik; ilk adımı sizinle atıyoruz.",
                    "Sevginin en güzel hâli bir sözle başlar; bizim sözümüz bu akşam."
                ]),
                ("Aile ağzından", [
                    "Kızımız ile oğlumuzun nişan törenine sizleri de davet etmekten mutluluk duyarız.",
                    "Evlatlarımızın mutluluğunu paylaşmak üzere nişan törenimizde sizleri aramızda görmek isteriz.",
                    "Ailelerimizin birleştiği bu hayırlı günde dualarınızla yanımızda olmanızı dileriz.",
                    "Çocuklarımızın ilk adımına şahit olmanız bizim için büyük mutluluk olacaktır.",
                    "Büyüklerimizin hayır duası ve sevdiklerimizin varlığıyla nişanlarını kutluyoruz.",
                    "Gençlerimizin nişan sevincine ortak olmanızı arzu ederiz."
                ])
            ],
            [
                ("Nişan davetiyesi ne zaman gönderilir?", "Genellikle 3–4 hafta önce. Online davetiyede misafirler tarihi tek dokunuşla takvimine ekleyebildiği için 2 hafta da yeterli olur."),
                ("Nişan davetiyesinde aile isimleri yazılır mı?", "Geleneksel nişanlarda kız ve erkek tarafının aile isimleri yazılır; daha samimi bir davette yalnızca çiftin isimleri de yeterlidir."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("soz", "soz", "Söz",
            "Söz merasimi, iki ailenin ilk resmi buluşmasıdır; davetiyesi de sıcak ve ölçülü olmalı. Geleneksel, samimi, kısa ve aile ağzından söz davetiyesi sözlerini derledik.",
            "Söz davetiyeleri genellikle yakın aile ve dostlara gider; bu yüzden samimi ama resmiyeti koruyan bir dil en uygunudur.",
            [
                ("Geleneksel", [
                    "Büyüklerimizin hayır duasıyla söz kesiyoruz. Bu samimi akşamda sevdiklerimizi yanımızda görmek isteriz.",
                    "Ailelerimizin bir araya geleceği bu güzel günde sizleri de aramızda görmekten mutluluk duyarız.",
                    "Hayırlı bir başlangıcın ilk adımı olan söz merasimimize teşriflerinizi rica ederiz.",
                    "Allah'ın izniyle söz kesiyoruz; dualarınızı ve güzel varlığınızı bekleriz.",
                    "İki ailenin gönül birliğini taçlandıracağımız söz törenimizde sizi de görmek isteriz.",
                    "Bir yuvanın temelini atacağımız bu akşamda dualarınızla yanımızda olun."
                ]),
                ("Samimi", [
                    "Ailelerimiz tanıştı, kalplerimiz zaten tanışıyordu. Söz törenimize bekleriz!",
                    "Bir fincan kahveyle başlayan yolculuğumuzda söz zamanı geldi.",
                    "Söz verdik, sözümüzü sevdiklerimizin yanında tazelemek istiyoruz.",
                    "Küçük bir akşam, büyük bir mutluluk: söz kesiyoruz.",
                    "Bu sefer söz sadece bizden değil, ailelerimizden de. Gelin, birlikte kutlayalım.",
                    "Sevdiklerimizle aynı sofrada, hayatımızın en güzel sözünü veriyoruz."
                ]),
                ("Kısa", [
                    "Söz kesiyoruz; sizi de bekleriz.",
                    "Hayırlı bir başlangıca davetlisiniz.",
                    "İlk söz, en sevdiklerimizle.",
                    "Kalplerimiz söz verdi.",
                    "Dualarınızla yanımızda olun.",
                    "Bir ömrün ilk sözü."
                ]),
                ("Aile ağzından", [
                    "Kızımızın söz merasiminde sizleri de aramızda görmekten mutluluk duyarız.",
                    "Oğlumuzun söz törenine teşrif ederek sevincimizi paylaşmanızı rica ederiz.",
                    "Evlatlarımızın hayırlı başlangıcına dualarınızla ortak olmanızı dileriz.",
                    "İki ailenin akraba olacağı bu güzel akşamda sizleri de bekleriz.",
                    "Gençlerimizin mutluluğunu paylaşmak üzere evimizde sizleri ağırlamak isteriz.",
                    "Söz merasimimizi varlığınızla şereflendirmenizi rica ederiz."
                ]),
                ("Romantik", [
                    "Kalbimiz çoktan söz vermişti; şimdi sıra ailelerimizin şahitliğinde.",
                    "Bir ömür sürecek hikâyenin ilk cümlesini bu akşam yazıyoruz.",
                    "Seninle verilen her söz bir dua; ilkini sevdiklerimizle paylaşıyoruz.",
                    "Aynı yola baş koyduk; ilk adımımıza siz de eşlik edin.",
                    "Sözümüz sevgiye, şahidimiz siz olun.",
                    "Gönüllerimizin birleştiği bu gün, ömrümüzün en kıymetli hatırası olacak."
                ])
            ],
            [
                ("Söz davetiyesi gerekli mi?", "Söz genellikle küçük bir aile buluşmasıdır; yine de kısa bir online davetiye tarih, saat ve adresi herkese aynı anda ulaştırır."),
                ("Söz ile nişan arasındaki fark nedir?", "Söz, ailelerin onayının verildiği küçük merasimdir; nişan ise yüzüklerin takıldığı daha kalabalık töreni ifade eder."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("kina", "kina", "Kına",
            "Kına gecesi, gelinin baba ocağından uğurlandığı duygusal ve eğlenceli bir gecedir. Duygusal, eğlenceli, geleneksel, kısa ve gelin ağzından kına davetiyesi sözlerini burada bulabilirsiniz.",
            "Kına davetiyesinde kına yakılacak saati ve kıyafet notunu (ör. bindallı, kırmızı aksesuar) programa ya da nota eklemek misafirlerinizi çok mutlu eder.",
            [
                ("Duygusal", [
                    "Gelinimizin baba ocağından uğurlandığı bu anlamlı gecede kına yakıp türküler söyleyeceğiz; sizi de aramızda görmek isteriz.",
                    "Annesinin duası, babasının gururu; kızımızın kına gecesinde gözyaşlarımızı ve sevincimizi paylaşmaya davetlisiniz.",
                    "Bir kızın en hüzünlü ve en mutlu gecesinde, kınamızı birlikte yakalım.",
                    "Yuvadan uçmaya hazırlanan kızımız için kına yakıyoruz; dualarınızı esirgemeyin.",
                    "Avuçlarına kına, kalbine dua yakacağımız gecede yanımızda olun.",
                    "Baba evinden gelin evine uzanan yolda son geceyi sevdiklerimizle geçirmek istiyoruz."
                ]),
                ("Eğlenceli", [
                    "Darbukalar hazır, halaylar sizi bekliyor! Kına gecemize davetlisiniz.",
                    "Kırmızılarınızı giyin, kınamızı yakmaya gelin!",
                    "Bu gece ağlamak yok, sadece eğlence var (belki biraz da yakalım mı yakmayalım mı).",
                    "Gelinin son bekâr gecesinde pist sizin! Kına gecemize bekleriz.",
                    "Türküler, oyunlar ve bolca kahkaha: kınamız sizsiz olmaz.",
                    "Kınalar yakılacak, göbekler atılacak. Kaçırmayın!"
                ]),
                ("Geleneksel", [
                    "Gelinimizin kınasını birlikte yakmak, bu güzel geceyi birlikte yaşamak dileğiyle.",
                    "Asırlık geleneğimiz kına gecemizde sizleri de aramızda görmekten mutluluk duyarız.",
                    "Yüklü kınamızı yakacağımız gecede hayır dualarınızla yanımızda olmanızı rica ederiz.",
                    "Kına tepsilerimiz mumlarla süslendi; kına gecemize teşriflerinizi bekleriz.",
                    "Gelinimizin avucuna altın, gönlüne mutluluk yakacağımız gecemize buyurun.",
                    "Yuva kuracak kızımızın kınasında türkülerimizi birlikte söyleyelim."
                ]),
                ("Kısa", [
                    "Kınamız var, sizi bekleriz!",
                    "Bu gece kına gecesi.",
                    "Kınalar yakılsın, sevinç paylaşılsın.",
                    "Gelinin gecesine davetlisiniz.",
                    "Kırmızı giy, kınaya gel.",
                    "Bir avuç kına, bir ömür dua."
                ]),
                ("Gelin ağzından", [
                    "Baba evindeki son gecemde en sevdiklerimin yanımda olmasını istiyorum. Kınama bekliyorum!",
                    "Kınamı sizinle yakmak istiyorum; gelin, bu geceyi birlikte unutulmaz yapalım.",
                    "Bekârlığa veda ederken yanımda olun; hem ağlayalım hem gülelim.",
                    "Annemin duası, sizin neşenizle kına gecem tamamlanacak.",
                    "En güzel kızlar kınama gelsin, halaylar benden!",
                    "Bu gece benim gecem, ama sizsiz eksik kalır."
                ])
            ],
            [
                ("Kına davetiyesine ne yazılır?", "Gelin ve damadın isimleri, tarih ve saat, mekân, varsa kıyafet notu ve kısa bir kına sözü. Online davetiyede müzik, konum ve katılım yanıtı da eklenir."),
                ("Kına gecesi davetiyesi ne zaman gönderilir?", "Düğün davetiyesiyle aynı anda ya da 2–3 hafta önce göndermek yaygındır."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("sunnet", "sunnet", "Sünnet",
            "Sünnet düğünü, şehzadenin erkekliğe attığı ilk adımı sevdiklerle kutladığımız mutlu bir gündür. Geleneksel, dini, eğlenceli, kısa ve çocuk ağzından sünnet davetiyesi sözlerini derledik.",
            "Çocuk ağzından yazılmış sözler misafirlerin en çok sevdiği seçenektir; çocuğunuzun adını isim alanına, sevdiği bir temayı (uzay, dinozor, süper kahraman) tasarıma yansıtın.",
            [
                ("Geleneksel", [
                    "Oğlumuzun sünnet düğününde mutluluğumuzu sizinle paylaşmak istiyoruz.",
                    "Şehzademizin erkekliğe ilk adımını attığı bu mutlu günde sizleri de aramızda görmek isteriz.",
                    "Oğlumuzun sünnet düğününü varlığınızla şereflendirmenizi rica ederiz.",
                    "Evladımızın bu anlamlı gününde dualarınızla yanımızda olmanızı dileriz.",
                    "Sünnet düğünümüzde sevincimize ortak olmanız bizi çok mutlu edecektir.",
                    "Şehzademizin mutlu gününe teşriflerinizi bekleriz."
                ]),
                ("Dini", [
                    "Peygamber Efendimizin sünnetini yerine getireceğimiz bu mübarek günde dualarınızla aramızda olun.",
                    "Allah'ın izniyle oğlumuzu sünnet ettiriyoruz; hayır dualarınızı bekleriz.",
                    "Evladımızın sünnet merasiminde, mevlit ve dualarımıza ortak olmanızı rica ederiz.",
                    "Rabbimizin bize emaneti oğlumuzun sünnet düğününe sizleri de davet ediyoruz.",
                    "Bu hayırlı günde okunacak mevlidimize ve düğünümüze teşrif ediniz.",
                    "Şehzademizin sağlıklı, hayırlı bir ömür sürmesi dileğiyle dualarınızı bekleriz."
                ]),
                ("Eğlenceli", [
                    "Palyaço, pasta, oyunlar ve bolca eğlence! Sünnet düğünüme bekliyorum.",
                    "Pelerinimi taktım, kılıcım hazır: şehzade düğününe davetlisiniz!",
                    "Bu sefer kral benim! Sünnet düğünümde eğlenmeye var mısınız?",
                    "Roketim hazır, yerini ayırdım; sünnet düğünümde uzaya uçuyoruz!",
                    "Dinozorlar, balonlar ve sürprizler: sünnet partime gel!",
                    "Bugün kahraman benim; gelip alkışlar mısın?"
                ]),
                ("Kısa", [
                    "Sünnet düğünüme davetlisin!",
                    "Şehzademizin mutlu günü.",
                    "Erkekliğe ilk adım, sizinle.",
                    "Dualarınızla bekleriz.",
                    "Bugün şehzade günü!",
                    "Sevincimize ortak olun."
                ]),
                ("Çocuk ağzından", [
                    "Artık kocaman bir delikanlı oluyorum! Bu mutlu günümde sizi de yanımda görmek istiyorum.",
                    "Annem ve babam düğünüm için her şeyi hazırladı; tek eksik sizsiniz!",
                    "Benim için çok önemli bir gün; gelip beni sevindirir misiniz?",
                    "Şehzade kıyafetimi giydim, sizi bekliyorum.",
                    "Hediyelerden çok sizin gelmeniz beni mutlu eder!",
                    "Sünnet düğünümde en sevdiklerim yanımda olsun istiyorum."
                ])
            ],
            [
                ("Sünnet davetiyesine ne yazılır?", "Çocuğun adı, tarih ve saat, mekân, varsa mevlit saati, aile isimleri ve kısa bir söz. Online davetiyede konum ve katılım yanıtı da yer alır."),
                ("Sünnet davetiyesi çocuk ağzından mı yazılmalı?", "Zorunlu değil ama misafirler çocuk ağzından yazılmış samimi sözleri çok sever; resmi bir dil de tercih edilebilir."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("dogum-gunu", "dogumgunu", "Doğum Günü",
            "Doğum günü davetiyesi; çocuk partisinden 30. yaş kutlamasına kadar her yaşa uygun, neşeli bir dil ister. Çocuk, yetişkin, esprili, kısa ve sürpriz parti için doğum günü davetiyesi sözlerini burada bulabilirsiniz.",
            "Sürpriz partilerde davetiyeye 'sürpriz, lütfen söylemeyin' notunu eklemeyi ve misafirlerden birkaç dakika erken gelmelerini istemeyi unutmayın.",
            [
                ("Çocuk doğum günü", [
                    "Pastam hazır, balonlar şişti, mumlar yanmayı bekliyor! Doğum günü partime gel, birlikte eğlenelim.",
                    "Kocaman oldum! Yeni yaşımı en sevdiğim arkadaşlarımla kutlamak istiyorum.",
                    "Oyunlar, sürprizler ve kocaman bir pasta: partime davetlisin!",
                    "Bir yaş daha büyüdüm; bu sevinci seninle paylaşmak istiyorum.",
                    "Prenses partisine davetlisin! Tacını takıp gelmeyi unutma.",
                    "Süper kahramanlar toplanıyor; görev yeri doğum günü partim!"
                ]),
                ("Yetişkin", [
                    "Yeni yaşımı sevdiklerimle kutlamak istiyorum. Sen de gel, birlikte eğlenelim!",
                    "Bir yaş daha olgunlaştım (öyle diyorlar). Bu akşamı sizinle kutlamak isterim.",
                    "Güzel bir sofra, güzel müzik ve güzel insanlar: doğum günüme bekliyorum.",
                    "Yılın en sevdiğim günü yaklaşıyor; yanımda olur musun?",
                    "Yeni yaşıma sizinle merhaba demek istiyorum.",
                    "Bu yıl en güzel hediye, sevdiklerimle bir arada olmak."
                ]),
                ("Esprili", [
                    "Yaşımı sormayın, pastaya bakın: mum sayısı tahmininize bırakıldı.",
                    "30'a giriyorum ama ruhum hâlâ 18. Kutlamaya gel!",
                    "Bir yaş daha yaşlanıyorum; acımı hafifletmek için pasta şart. Sen de gel.",
                    "Hediye zorunlu değil ama pasta yemek zorunlu!",
                    "Mumlarım yangın yönetmeliğini zorlamadan kutlayalım.",
                    "Yaş sadece bir sayı; parti ise bir zorunluluk!"
                ]),
                ("Kısa", [
                    "Doğum günüme bekliyorum!",
                    "Pasta var, sen de gel.",
                    "Yeni yaş, yeni kutlama.",
                    "Bir yaş daha, bir parti daha!",
                    "Mumları birlikte üfleyelim.",
                    "Partide görüşürüz!"
                ]),
                ("Sürpriz parti", [
                    "Şşş! Sürpriz bir doğum günü partisi hazırlıyoruz; lütfen kimseye söyleme.",
                    "Onun haberi yok ama senin olsun: sürpriz partide yerini ayırdık.",
                    "Sürpriz için zamanında gel; ışıkları kapatıp birlikte bağıracağız!",
                    "Bu bir gizli görev: sürpriz doğum günü partisi. Katılır mısın?",
                    "Sevdiğimiz birinin doğum gününü sürprizle kutluyoruz; sakın ağzından kaçırma!",
                    "Sürpriz başarılı olursa pasta bizden, kahkahalar sizden."
                ])
            ],
            [
                ("Doğum günü davetiyesi kaç gün önce gönderilir?", "Çocuk partileri için 1–2 hafta önce göndermek yeterlidir; yetişkin kutlamalarında 2–3 hafta öncesi idealdir."),
                ("Doğum günü davetiyesine ne yazılır?", "Doğum günü sahibinin adı ve yaşı, tarih ve saat, mekân, varsa tema ya da kıyafet notu ve kısa bir davet sözü."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("bebek", "bebek", "Bebek",
            "Baby shower, cinsiyet partisi, diş buğdayı, mevlit ya da hoş geldin bebek kutlaması... Minik misafirinizi karşılarken kullanabileceğiniz bebek davetiyesi sözlerini burada bulabilirsiniz.",
            "Baby shower davetiyesine hediye listesi ya da bebeğin cinsiyeti hakkında bir not eklemek misafirlerin işini kolaylaştırır.",
            [
                ("Baby shower", [
                    "Minik misafirimizi karşılamadan önce sevdiklerimizi bir araya getirmek istiyoruz. Baby shower partimize bekleriz!",
                    "Ailemize yeni bir üye katılıyor; bu tatlı heyecanı sizinle paylaşmak istiyoruz.",
                    "Leylek yolda! Gelmeden önce onu birlikte kutlayalım.",
                    "Pembe mi, mavi mi, fark etmez; mutluluğumuz kocaman. Baby shower'ımıza davetlisiniz.",
                    "Minik patiklerin sahibine hoş geldin demek için toplanıyoruz.",
                    "Bebeğimiz gelmeden önce bir kutlama hakkı istedik; yanımızda olun!"
                ]),
                ("Cinsiyet partisi", [
                    "Kız mı, erkek mi? Birlikte öğrenmek istiyoruz! Cinsiyet partimize bekleriz.",
                    "Balonu birlikte patlatalım, sürprizi birlikte yaşayalım.",
                    "Tahminlerinizi yanınızda getirin; bebeğimizin cinsiyetini sizinle öğreneceğiz.",
                    "Pembe takım mı, mavi takım mı? Tarafını seç ve partimize gel!",
                    "En güzel sürprizi sevdiklerimizle paylaşmak istiyoruz.",
                    "Merakla beklenen an geldi; cinsiyet partimizde sizi de görmek isteriz."
                ]),
                ("Mevlit ve dua", [
                    "Rabbimizin bize lütfettiği evladımız için mevlit okutuyoruz; dualarınızla aramızda olmanızı rica ederiz.",
                    "Bebeğimizin hayırlı ve sağlıklı bir ömür sürmesi dileğiyle okutacağımız mevlide davetlisiniz.",
                    "Minik misafirimizin dünyaya gelişine şükür için mevlidimize teşrif ediniz.",
                    "Dualarınızla büyüsün diye mevlidimizde sizleri bekliyoruz.",
                    "Evladımızın adının okunacağı bu hayırlı günde aramızda olun.",
                    "Şükrümüzü dualarınızla taçlandırmak isteriz."
                ]),
                ("Diş buğdayı", [
                    "Minik bir inci gibi ilk dişim çıktı! Diş buğdayımda sizi de görmek istiyorum.",
                    "Diş buğdayımız kaynatıldı; makas mı, kalem mi, kitap mı seçeceğimi birlikte görelim.",
                    "İlk dişimizi kutluyoruz; tatlı bir sofrada buluşalım.",
                    "Bebeğimizin ilk dişi için diş buğdayı hazırladık; afiyetle yemeye gelin!",
                    "Gülüşüm artık bir dişli! Bu sevince ortak olun.",
                    "Hangi mesleği seçeceğimi merak ediyorsanız diş buğdayıma gelin."
                ]),
                ("Kısa", [
                    "Minik misafirimize hoş geldin diyelim.",
                    "Ailemiz büyüyor!",
                    "Leylek yolda, siz de gelin.",
                    "Küçük mucizemizi kutluyoruz.",
                    "Bebeğimiz için toplanıyoruz.",
                    "Bir tatlı heyecan, sizinle."
                ])
            ],
            [
                ("Baby shower davetiyesi ne zaman gönderilir?", "Doğumdan 4–8 hafta önce yapılan baby shower için davetiyeyi 2–3 hafta önce göndermek uygundur."),
                ("Bebek mevlidi davetiyesine ne yazılır?", "Bebeğin adı, mevlit tarihi ve saati, mekân, ailenin adı ve kısa bir dua cümlesi yeterlidir."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("mezuniyet", "mezuniyet", "Mezuniyet",
            "Yılların emeği bir diplomayla taçlanırken bu gururu sevdiklerinizle paylaşın. Tören, balo, aile ağzından, esprili ve kısa mezuniyet davetiyesi sözlerini derledik.",
            "Mezuniyet töreni ile kutlama farklı yerlerdeyse ikisini de programa ayrı satırlar olarak ekleyin; misafirler hangisine katılacağını kolayca görsün.",
            [
                ("Tören", [
                    "Yılların emeği taçlanıyor! Bu gurur dolu günü sevdiklerimle birlikte kutlamak istiyorum.",
                    "Diploma törenimde en büyük destekçilerimin yanımda olmasını isterim.",
                    "Uzun bir yolun sonunda kepimi atacağım anda sizi de görmek isterim.",
                    "Emeklerimin karşılığını alacağım bu özel günde yanımda olun.",
                    "Mezuniyet törenime teşrif ederek mutluluğumu paylaşmanızı rica ederim.",
                    "Bu başarı biraz da sizin; törenimde birlikte gurur duyalım."
                ]),
                ("Balo", [
                    "Kitapları kapattık, dans pistini açıyoruz! Mezuniyet balomuza davetlisiniz.",
                    "Şıklığınızı kuşanın; yılların yorgunluğunu bu gece dansla atıyoruz.",
                    "Son sınav bitti, sıra en güzel gecede. Baloda görüşelim!",
                    "Mezuniyet balomuzda yıllıkların son sayfasını birlikte dolduralım.",
                    "Bu gece ders yok, sadece müzik ve anılar var.",
                    "Kep havaya, eller havaya! Mezuniyet partimize bekleriz."
                ]),
                ("Aile ağzından", [
                    "Evladımızın mezuniyet sevincini sizlerle paylaşmaktan mutluluk duyarız.",
                    "Kızımızın emeklerinin taçlanacağı bu günde gururumuza ortak olun.",
                    "Oğlumuzun diploma töreninde sizleri de aramızda görmek isteriz.",
                    "Yıllarca uykusuz geceler geçiren evladımızı birlikte alkışlayalım.",
                    "Mezuniyet kutlamamızda en sevdiklerimizi yanımızda görmek istiyoruz.",
                    "Evladımızın bu başarısını dualarınız ve varlığınızla taçlandırın."
                ]),
                ("Esprili", [
                    "Dört yıl, sayısız kahve ve birkaç bütünleme sonra... mezun oldum!",
                    "Sonunda 'ne zaman bitiyor?' sorusuna cevap verebiliyorum: bitti! Kutlamaya gel.",
                    "Diplomamı aldım, şimdi sıra kutlamada. CV'mi sonra konuşuruz.",
                    "Hocalarım da inanamadı ama mezun oluyorum!",
                    "Kepi havaya atacağım, tutmazsam siz yakalayın.",
                    "Öğrenci indirimlerine veda ediyorum; teselli için yanımda olun."
                ]),
                ("Kısa", [
                    "Mezun oldum, kutlamaya bekliyorum!",
                    "Kepler havaya!",
                    "Emeğin taçlandığı gün.",
                    "Diploma günü, sizinle.",
                    "Bir başarı, bir kutlama.",
                    "Gurur günümde yanımda olun."
                ])
            ],
            [
                ("Mezuniyet davetiyesine ne yazılır?", "Mezunun adı, okul ve bölüm, tören ya da kutlama tarihi ve saati, mekân ve kısa bir davet sözü."),
                ("Mezuniyet davetiyesi kime gönderilir?", "Aileye, yakın akrabalara, arkadaşlara ve süreçte destek olan öğretmenlere gönderilebilir."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("asker-ugurlama", "asker", "Asker Uğurlama",
            "Vatan görevine giden aslanımızı davul zurnayla, dualarla uğurlamak köklü bir geleneğimizdir. Geleneksel, duygusal, coşkulu, kısa ve aile ağzından asker uğurlama davetiyesi sözlerini burada bulabilirsiniz.",
            "Uğurlama yemeği ile otogar ya da garda yapılacak uğurlamanın saatini programa ayrı ayrı yazın; misafirler hangisine katılacağını bilsin.",
            [
                ("Geleneksel", [
                    "Vatan görevine uğurlayacağımız aslanımız için düzenlediğimiz uğurlama yemeğinde sizleri de aramızda görmek isteriz.",
                    "Askerimizi davul zurnayla, dualarla uğurluyoruz; teşriflerinizi bekleriz.",
                    "Oğlumuzun vatan görevine uğurlanacağı bu anlamlı günde yanımızda olun.",
                    "Mehmetçiğimizi hayır dualarınızla uğurlamak üzere sizleri davet ediyoruz.",
                    "Askerimizin elini öpüp alnını kınalayacağımız uğurlamamıza bekleriz.",
                    "Vatan sana emanet; uğurlamamızda sizleri de görmek isteriz."
                ]),
                ("Duygusal", [
                    "Bir annenin duası, bir babanın gururu: oğlumuzu vatan görevine uğurluyoruz.",
                    "Yolun açık, bahtın güzel olsun aslanım; uğurlamanda en sevdiklerin yanında.",
                    "Gözümüz arkada değil, gönlümüz yanında; askerimizi birlikte uğurlayalım.",
                    "Dönene kadar dualarımız onunla; uğurlamamızda sizinkiler de olsun.",
                    "Kardeşimizi vatan görevine uğurlarken bu anlamlı gecede yanımızda olun.",
                    "Hasret başlıyor ama gurur daha büyük; uğurlamamıza bekleriz."
                ]),
                ("Coşkulu", [
                    "Davullar çalınacak, halaylar çekilecek! Askerimizi coşkuyla uğurluyoruz.",
                    "Bayraklarımızı alıp gelin; aslanımızı gönül rahatlığıyla uğurlayalım!",
                    "Uğurlama gecemizde davul zurna sizi bekliyor.",
                    "Askerlik yolu açık olsun! Coşkulu uğurlamamıza davetlisiniz.",
                    "Kına yakılacak, horon tepilecek; askerimizi böyle uğurlarız!",
                    "Mehmetçik yola çıkıyor, siz de alkışlamaya gelin!"
                ]),
                ("Kısa", [
                    "Askerimizi uğurluyoruz.",
                    "Vatan görevine dualarla.",
                    "Yolun açık olsun aslanım!",
                    "Uğurlamamıza bekleriz.",
                    "Askerimiz yola çıkıyor.",
                    "Dualarınızla uğurlayalım."
                ]),
                ("Aile ağzından", [
                    "Oğlumuzu vatan görevine uğurlarken sizleri de aramızda görmek isteriz.",
                    "Evladımızın askerlik uğurlamasında dualarınızla yanımızda olmanızı rica ederiz.",
                    "Kardeşimizin uğurlama yemeğine teşrif ederek bizi mutlu edin.",
                    "Ailemizin aslanını birlikte uğurlayalım.",
                    "Torunumuzun asker uğurlamasında sevdiklerimizi yanımızda görmek istiyoruz.",
                    "Askerimizin yolunu dualarınızla aydınlatın."
                ])
            ],
            [
                ("Asker uğurlama davetiyesine ne yazılır?", "Askerin adı, uğurlama yemeğinin tarihi, saati ve mekânı, varsa otogar ya da gar saati ve kısa bir dua cümlesi."),
                ("Asker uğurlama davetiyesi ne zaman gönderilir?", "Sevk tarihi belli olduktan sonra, genellikle 1–2 hafta önce gönderilir."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ]),

        new("acilis", "acilis", "Açılış",
            "Dükkân, kafe, ofis ya da mağaza açılışınızı; gala ve lansmanlarınızı profesyonel bir davetle duyurun. Resmi, samimi, kafe ve restoran, kurumsal etkinlik ve kısa açılış davetiyesi sözlerini derledik.",
            "Açılış davetiyesinde ikram, açılış indirimi ya da kurdele kesim saati gibi bir çekici detay eklemek katılımı artırır.",
            [
                ("Resmi", [
                    "Yeni yolculuğumuzun ilk gününde sizleri de aramızda görmekten mutluluk duyarız.",
                    "İşletmemizin açılış törenine teşriflerinizi rica ederiz.",
                    "Emeklerimizin hayat bulduğu bu özel günde açılışımızı varlığınızla onurlandırın.",
                    "Kapılarımızı ilk kez açtığımız bu anlamlı günde sizleri ağırlamak isteriz.",
                    "Yeni adresimizde ilk misafirlerimiz arasında olmanızdan memnuniyet duyarız.",
                    "Açılış kurdelemizi birlikte kesmek üzere sizleri davet ediyoruz."
                ]),
                ("Samimi", [
                    "Hayalimiz gerçek oldu, kapılarımızı açıyoruz! İlk günümüzde yanımızda olun.",
                    "Yeni dükkânımızın ilk çayı bizden; açılışımıza bekleriz.",
                    "Uzun bir hazırlığın sonunda açılıyoruz; bu sevinci sizinle paylaşmak istiyoruz.",
                    "Mahallemizin yeni durağı açılıyor; tanışmaya gelin!",
                    "Kepenklerimizi sizin için kaldırıyoruz.",
                    "İlk günümüzün en güzel kısmı siz olun."
                ]),
                ("Kafe ve restoran", [
                    "Kahve makinelerimiz ısındı, fırınımız hazır! Açılışımızda ilk tadımlar bizden.",
                    "Yeni lezzet durağımız açılıyor; açılış akşamımıza davetlisiniz.",
                    "Masalarımız kuruldu, mumlarımız yandı; açılış gecemizde sizi ağırlamak isteriz.",
                    "İlk tabağımızı sizinle paylaşmak istiyoruz.",
                    "Müzik, ikram ve sürprizlerle dolu açılış gecemize bekleriz.",
                    "Taze kahve, sıcak börek ve güler yüz: açılışımıza buyurun."
                ]),
                ("Kurumsal etkinlik", [
                    "Çeyrek asırlık yolculuğumuzu kutladığımız gala gecemize katılımınızı rica ederiz.",
                    "Aylardır üzerinde çalıştığımız yeniliği ilk kez sahnede tanıtıyoruz; lansmanımızda aramızda olun.",
                    "İş ortaklarımız ve dostlarımızla buluşacağımız yıl sonu etkinliğimize davetlisiniz.",
                    "Yeni ofisimizin açılışında ekibimizle tanışmanızdan mutluluk duyarız.",
                    "Başarılarımızı birlikte kutlamak üzere ödül gecemize teşriflerinizi bekleriz.",
                    "Markamızın yeni dönemini sizinle başlatmak istiyoruz."
                ]),
                ("Kısa", [
                    "Açılıyoruz, sizi bekleriz!",
                    "Kapılarımız sizin için açık.",
                    "Yeni adresimizde buluşalım.",
                    "İlk günümüze davetlisiniz.",
                    "Kurdele kesimine bekleriz.",
                    "Hayalimiz açılıyor."
                ])
            ],
            [
                ("Açılış davetiyesine ne yazılır?", "İşletmenin adı, açılış tarihi ve saati, adres ve konum, varsa ikram ya da açılış kampanyası ve kısa bir davet sözü."),
                ("Açılış davetiyesi kimlere gönderilir?", "Müşterilere, komşu esnafa, tedarikçilere, iş ortaklarına ve yakın çevrenize. Online davetiye sosyal medyada da kolayca paylaşılır."),
                ("Bu sözleri kullanabilir miyim?", "Evet, tüm sözleri ücretsiz kopyalayıp kendi davetiyenizde kullanabilirsiniz.")
            ])
    ];
}
