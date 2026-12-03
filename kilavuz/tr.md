# Technoscope vMix Guest Panel · Kullanım kılavuzu {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Ana ekran](../ekran/panel-tr-acik.png)

## Ne işe yarar? {#ne}

3 konuklu canlı yayınlar için hazır bir vMix grafiği ve onu yöneten küçük bir program. Grafikte üç kamera çerçevesi, her konuğun isim ve unvan bandı, alt bantta logo, gündem başlığı, kayan yazı, saat, tarih ve yer bilgisi, üstte CANLI rozeti ve bir etiket var.

Grafik vMix'e **Web Browser** girişi olarak eklenir. Bütün yazıları programdan girersiniz; **Yayına gönder** deyince vMix'teki grafik yaklaşık 1 saniyede değişir. vMix'te Reload'a basmanız gerekmez, grafik titremez.

## Hızlı başlangıç {#hizli}

1. Zip'i indirin, açın, exe'ye çift tıklayın. Kurulum gerekmez.
2. **Logo ve vMix** bölümünde **…** düğmesine basıp şablon için bir klasör seçin (örn. `D:\vMix\Technoscope`). Program şablonu oraya kurar.
3. **vMix adresini kopyala**'ya basın.
4. vMix'te **Add Input → Web Browser** açın. Adresi **URL** kutusuna yapıştırın, **Width 3840**, **Height 2160** yazın (1080p projede 1920 × 1080), **OK**'e basın.
5. Programda isimleri ve diğer bilgileri yazın, **Yayına gönder**'e (F5) basın.

> Windows "bilinmeyen yayıncı" uyarısı verirse: **Ek bilgi → Yine de çalıştır**.

## vMix ayarları {#vmix}

- **Giriş türü:** Web Browser. Browser Version olduğu gibi kalabilir, CSS kutusu boş kalır.
- **Width / Height:** programdaki **Çözünürlük** ile aynı olmalı: 2160p için 3840 × 2160, 1080p için 1920 × 1080. vMix'in önerdiği 4096 değerini 3840 yapın; yoksa grafik sağa kayar.
- **Kameralar:** grafiği en üst katmana (Overlay ya da Multi View'da en üste) koyun. Kamera çerçevelerinin içi şeffaftır; kameraları alttan çerçevelere oturtun.
- **Klasör:** vMix'teki URL ile programdaki klasör aynı olmalı. Şablonu başka bir yere kopyalarsanız program o kopyayı güncellemez.
- Grafik yazı tipleri (Chakra Petch, Inter) internetten yüklenir. Bilgisayar internete bağlı değilse Windows'un yazı tipiyle görünür.

## Konuklar {#konuklar}

- Üç satır soldan sağa üç kamera çerçevesine karşılık gelir.
- **İsim** ve **unvan** ekranda yazdığınız gibi görünür (büyük ya da küçük harf). **Unvan** isteğe bağlıdır.
- **Göster** kutusu o konuğun isim bandını gösterir ya da yumuşakça gizler. İsim ve unvan boşsa bant kendiliğinden gizlenir.
- **Konuk listesi:** sık gelen konukları kaydedin.
  - **+** satırdaki isim ve unvanı listeye ekler (aynı isim varsa unvanını günceller).
  - Listeden bir kişi seçince isim ve unvan o satıra yazılır.
  - **−** seçili kişiyi listeden siler.

## Yayın bilgileri {#yayin}

| Alan | Nerede görünür |
|---|---|
| Gündem etiketi | Alt bantta mavi kutu (örn. GÜNDEM). Boşsa gizlenir. |
| Gündem başlığı | Alt bantta büyük yazı |
| Kayan yazı | Alt bantta kayan satır. Boşsa gizlenir. |
| Kayan yazı hızı | Bir turun kaç saniye sürdüğü. Küçük sayı = hızlı. |
| Üst etiket | Sağ üstteki etiket |
| CANLI rozeti | Sol üstteki kırmızı noktalı rozet; yazısı değiştirilebilir |
| Saat ve tarih | Sağ alttaki saat ve tarih (bilgisayarın saati) |
| Yer bilgisi | Saatin altında, örn. İSTANBUL ya da STÜDYO 2 |

- **Yayına gönder (F5 ya da Ctrl+Enter):** değişiklikleri vMix'e gönderir.
- **Her değişiklikte otomatik gönder:** yazmayı bıraktıktan yarım saniye sonra kendiliğinden gönderir. Canlı yayında yazarken ekranda harf harf değişmesini istemiyorsanız kapalı tutun.
- Gönderilmemiş değişiklik varsa sağ altta turuncu uyarı görünür.
- Tarih, programın diliyle yazılır (Türkçe, English, Deutsch).

## Logo {#logo}

- **technoscope · yuvarlak** ve **technoscope · yatay banner** şablonun içinde hazırdır.
- **Kendi logom:** **Dosya seç…** ile PNG, JPG, WEBP, SVG ya da GIF seçin. Şeffaf arka planlı PNG en iyisidir. **Yuvarlak** ya da **Yatay** görünümü seçin (program resmin oranına bakıp tahmin eder).
- Program logoyu şablon klasörüne `ozel_logo` adıyla kopyalar. Aynı dosyayı değiştirip tekrar gönderirseniz yeni hali görünür.

## Sorunlar {#sorunlar}

**Grafik vMix'te hiç değişmiyor.** Programdaki klasör ile vMix'teki URL aynı klasörü mü gösteriyor? **vMix adresini kopyala** ile adresi yeniden alıp karşılaştırın. Sağ altta "Gönderildi" yazıyor mu?

**Grafik kaymış ya da kesik.** vMix'te girişin Width / Height değerleri programdaki çözünürlükle aynı olmalı (3840 × 2160 ya da 1920 × 1080).

**Şablonu güncellemek istiyorum.** Yeni program sürümü yeni şablonla gelir. **Şablonu kur / yenile**'ye basın; isimler ve ayarlar korunur. Sonra vMix'te girişe bir kez sağ tıklayıp **Reload** deyin.

**Logo görünmüyor.** Dosya taşınmış ya da silinmiş olabilir; programda "Dosya bulunamadı" yazar. Logoyu yeniden seçin.

**"Gönderilemedi" hatası.** Klasöre yazma izni yok ya da dosya başka bir programda açık. Başka bir klasör seçin.

Soru ve öneriler için: başlıktaki **İletişim** bağlantısı ya da info@technoscopetv.com
