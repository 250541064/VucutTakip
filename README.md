<img src="docs/logo.svg" alt="VucutTakip logosu" width="96">

# Akıllı Vücut Gelişim ve Beslenme Takip Sistemi (VucutTakip)

Nesne Tabanlı Programlama dersi dönem projesi. Kullanıcının vücut ölçümlerini, öğünlerini ve kilo hedeflerini takip eden; kalori ihtiyacını hesaplayan, grafik ve rapor üreten, yapay zekâ destekli bir Windows masaüstü uygulaması.

**[Proje raporu (PDF)](docs/VucutTakip-Proje-Raporu.pdf)**: veritabanı şeması, sınıf diyagramları, ekranlar ve karşılaşılan zorluklar.

![Özet](docs/ekranlar/ozet-panel.png)

## Kurulum ve çalıştırma

**Gerekenler**

- Windows 10 veya 11 (64 bit) ve internet bağlantısı (ilk derlemede paketler indirilir)
- **Visual Studio 2026** (Community yeterli) ve kurulumunda:
  - **.NET masaüstü geliştirme** iş yükü (.NET 10 SDK ile)
  - *Tek tek bileşenler* sekmesinden **SQL Server Express LocalDB**

DevExpress'i ayrıca kurmak gerekmez; paketleri Visual Studio nuget.org'dan kendisi indirir.

**Adımlar**

1. Bu sayfada **Code → Download ZIP** ile projeyi indirin ve ZIP'i bir klasöre **çıkarın** (ya da `git clone https://github.com/250541064/VucutTakip.git`).
2. `VucutTakip.sln` dosyasını Visual Studio ile açın.
3. Alttaki "NuGet paketleri geri yükleniyor" işleminin bitmesini bekleyin. İlk seferde birkaç dakika sürebilir.
4. Başlangıç projesinin **VucutTakip.UI** olduğunu kontrol edip **F5**'e basın.

Veritabanı ilk açılışta örnek besin kataloğuyla birlikte kendiliğinden oluşur; SQL betiği çalıştırmak gerekmez. İlk iş olarak **Kullanıcılar** ekranından bir kullanıcı, sonra **Ölçümler** ekranından bir ölçüm ekleyin.

**DevExpress lisans uyarısı:** Proje, DevExpress'in deneme sürümüyle geliştirildi. Derlerken `DX1000` / `DX1001` uyarısı ve çalışırken deneme penceresi görülebilir; Excel çıktısında da deneme notu bulunur. Lisans hatası alırsanız [DevExpress Download Manager](https://www.devexpress.com/DX1001)'dan ücretsiz 30 günlük deneme anahtarını indirip `%AppData%\DevExpress\DevExpress_License.txt` konumuna koyun.

### Yapay zekâ asistanı (isteğe bağlı)

Diğer bütün ekranlar anahtar olmadan çalışır. Asistan için:

1. [Google AI Studio](https://aistudio.google.com/apikey)'dan bir Gemini API anahtarı alın.
2. `VucutTakip.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın.
3. `Gemini:ApiKey` alanına anahtarınızı yazıp uygulamayı yeniden derleyin.

`appsettings.json` `.gitignore` içindedir; anahtar repoya yüklenmez. Farklı bir SQL Server kullanmak için bağlantı dizesi de aynı dosyadan değiştirilir.

### Sorun giderme

| Belirti | Çözüm |
|---|---|
| "Veritabanı hazırlanamadı" | Visual Studio Installer → Değiştir → Tek tek bileşenler → *SQL Server Express LocalDB* |
| .NET 10 hedeflenemiyor | Visual Studio'yu 2026 sürümüne güncelleyin |
| "Sınıf kitaplığı doğrudan başlatılamaz" | `VucutTakip.UI` projesini başlangıç projesi yapın |
| `DX1004` hatası | DevExpress deneme süresi dolmuş; geçerli bir lisans anahtarı gerekir |

## Özellikler

- **Özet:** seçilen günün öğünleri ve kalan kalorisi, kilo grafiği, BKİ ve günlük enerji ihtiyacı
- **Kullanıcılar, ölçümler, öğünler, besinler, hedefler:** ekleme, listeleme, güncelleme, silme ve doğrulama
- **Kalori planı:** Mifflin–St Jeor veya Harris–Benedict formülü; hedefe ve süreye göre, güvenli sınırlar içinde
- **Raporlar:** tarih aralığı özeti, iki ölçümü karşılaştırma, Excel ve PDF çıktısı
- **Yapay zekâ asistanı:** kullanıcının verilerine göre öneri ve soru-cevap (ad-soyad gönderilmez)

| Ölçümler | Öğünler |
|---|---|
| ![Ölçümler](docs/ekranlar/olcumler.png) | ![Öğünler](docs/ekranlar/ogunler.png) |

| Hedefler | Raporlar |
|---|---|
| ![Hedefler](docs/ekranlar/hedefler.png) | ![Raporlar](docs/ekranlar/raporlar.png) |

| Yapay zekâ asistanı | Asistanın cevabı |
|---|---|
| ![Asistan](docs/ekranlar/asistan.png) | ![Asistanın cevabı](docs/ekranlar/asistan-cevap.png) |

## Teknolojiler

C# / .NET 10, Windows Forms, DevExpress WinForms 26.2, QuestPDF (PDF raporu, Community lisansı), Entity Framework Core 10 (Code First, migration), SQL Server LocalDB, Google Gemini API, xUnit

## Proje yapısı

| Proje | Görevi |
|---|---|
| `VucutTakip.Entities` | Varlık sınıfları, enum'lar, doğrulama kuralları |
| `VucutTakip.DataAccess` | DbContext, tablo ayarları, migration'lar, repository sınıfları |
| `VucutTakip.Business` | Servisler, hesaplayıcılar, rapor ve yapay zekâ servisi |
| `VucutTakip.UI` | DevExpress ekranları, grafikler, Excel ve PDF çıktısı |
| `VucutTakip.Tests` | Hesaplama ve iş kuralı testleri (Test → Tüm Testleri Çalıştır) |

Nesne tabanlı kavramların kullanıldığı başlıca yerler: soyut sınıf ve kalıtım (`BaseEntity`, `ServisBase<T>`, `ModulBase`), arayüz ve çok biçimlilik (`IBmrHesaplayici`, `IRepository<T>`, `IRaporAktarici`, `IYapayZekaServisi`), kapsülleme (varlıkların `Dogrula` kuralları), özel istisnalar (`DogrulamaException`, `IslemException`).

## Yapay zekâ kullanım beyanı

- **Geliştirme sırasında:** Kodun yazılması, denetlenmesi, testleri ve belgeleri Anthropic Claude yardımıyla hazırlandı.
- **Uygulamanın içinde:** Asistan ekranı Google Gemini API'yi kullanır.

## Not

Uygulamadaki hesaplar ve öneriler bilgilendirme amaçlıdır, tıbbi tavsiye değildir.
