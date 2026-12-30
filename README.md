# Hastane Otomasyonu

Poliklinik randevularını, muayeneleri, reçeteleri ve hasta geçmişini yöneten bir Windows masaüstü uygulaması. **Nesne Tabanlı Programlama** dersinin dönem projesi olarak C#, DevExpress WinForms ve SQL Server ile geliştirilmiştir.

Personel kendi hesabıyla giriş yapar; yönetici, danışma görevlisi ve doktor yalnızca kendi işine ait ekranları görür. Uygulama, Google Gemini ile hastanın şikâyetine uygun bölümü önerir ve doktorun notlarını hastanın anlayacağı bir dile çevirir.

![Genel bakış ekranı](docs/ekranlar/genel-bakis.png)

## Özellikler

- **Üyelik, giriş ve roller:** Doktor veya danışma görevlisi giriş ekranından üye olur ve görevini kendisi seçer; hesap, yönetici onaylayınca açılır. Yetkisi olmayan ekran ve düğmeler gösterilmez, servisler de yetkisiz işlemi reddeder.
- **Genel bakış:** Hasta, doktor ve randevu sayıları; seçilen dönem için günlük, bölüme göre ve duruma göre grafikler.
- **Randevular:** Yalnızca doktorun boş saatleri seçilebilir. Hafta sonuna, geçmişe, mesai dışına veya dolu bir saate randevu verilemez.
- **Muayene ve reçete:** Tanı, doktor notları, tedavi planı ve ilaç listesi tek pencerede kaydedilir.
- **Hastalar, doktorlar, bölümler, kullanıcılar:** Ekleme, düzenleme, silme ve arama. Geçmişi olan kayıt silinmez, pasife alınır ve geri getirilebilir.
- **Yapay zekâ asistanı:** Şikâyete göre bölüm ve aciliyet önerisi, doktor notundan hasta özeti.
- **Raporlar:** Reçete, hasta geçmişi ve istatistik raporu; tüm listeler Excel'e ve PDF'e aktarılabilir, yazdırılabilir.

| Giriş | Üye olma |
| --- | --- |
| ![Giriş penceresi](docs/ekranlar/giris.png) | ![Üye olurken görevin seçilmesi](docs/ekranlar/uye-ol.png) |

| Üyelik onayı | Doktorun gördüğü ekran |
| --- | --- |
| ![Onay bekleyen hesapların göründüğü Kullanıcılar ekranı](docs/ekranlar/kullanicilar.png) | ![Doktorun kendi randevuları](docs/ekranlar/randevularim.png) |

| Randevular | Randevu verme |
| --- | --- |
| ![Randevu listesi](docs/ekranlar/randevular.png) | ![Yeni randevu penceresi](docs/ekranlar/randevu-penceresi.png) |

| Muayene ve reçete | Yapay zekâ asistanı |
| --- | --- |
| ![Muayene penceresi](docs/ekranlar/muayene.png) | ![Yapay zekâ ekranı](docs/ekranlar/yapay-zeka.png) |

| Hastalar | Doktorlar |
| --- | --- |
| ![Hasta listesi](docs/ekranlar/hastalar.png) | ![Doktor listesi](docs/ekranlar/doktorlar.png) |

Görüntülerdeki kişiler ve kimlik numaraları uydurmadır; hastalar, doktorlar ve randevular uygulamanın ilk açılışta eklediği örnek verilerdir.

### Roller

| İşlem | Yönetici | Danışma | Doktor |
| --- | :---: | :---: | :---: |
| Genel bakış ve istatistik raporu | ✓ | ✓ | |
| Hasta kaydı | ✓ | ✓ | |
| Randevu verme, erteleme, iptal | ✓ | ✓ | |
| Randevuları görme | ✓ | ✓ | yalnızca kendisininkiler |
| Muayene, reçete, hasta geçmişi | ✓ | | yalnızca kendi hastaları |
| Yapay zekâ asistanı | ✓ | ✓ | ✓ |
| Doktor, bölüm ve kullanıcı yönetimi | ✓ | | |
| Üyelikleri onaylama | ✓ | | |

## Teknolojiler

| Alan | Kullanılan |
| --- | --- |
| Dil ve platform | C# 12, .NET 8 (Windows Forms) |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz, grafik ve rapor | DevExpress WinForms 25.2.3 |
| Veritabanı | SQL Server (LocalDB, Express veya tam sürüm) |
| Veri erişimi | Entity Framework Core 8, Code First, Fluent API, Migrations |
| Yapay zekâ | Google Gemini API (`HttpClient` ile) |
| Altyapı | Microsoft.Extensions: Dependency Injection, Configuration, Logging, Http |

## Kurulum

### Gerekenler

- Windows 10 veya 11
- Visual Studio 2026, **.NET masaüstü geliştirme** iş yüküyle
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (Visual Studio Installer'da **SQL Server Express LocalDB** bileşeni) veya başka bir SQL Server
- DevExpress lisansı veya deneme sürümü. Paketler nuget.org'dan otomatik iner.
- İsteğe bağlı: [Google AI Studio](https://aistudio.google.com/apikey) üzerinden alınan bir Gemini API anahtarı. Anahtar olmadan yapay zekâ dışındaki her şey çalışır.

### Adımlar

1. Depoyu indirin ve klasörüne girin.

2. Ayar şablonunu `appsettings.json` adıyla kopyalayın:

   ```powershell
   Copy-Item HospitalAutomation.UI\appsettings.example.json HospitalAutomation.UI\appsettings.json
   ```

3. `HospitalAutomation.UI\appsettings.json` dosyasındaki yer tutucuları kendi değerlerinizle değiştirin:

   | Yer tutucu | Yazılacak değer |
   | --- | --- |
   | `SUNUCU_ADI` | LocalDB için `(localdb)\\MSSQLLocalDB`, SQL Server Express için genellikle `.\\SQLEXPRESS` |
   | `VERITABANI_ADI` | `HospitalAutomationDb` |
   | `GEMINI_API_ANAHTARINIZ` | Kendi Gemini API anahtarınız (isteğe bağlı) |

   Dosya JSON biçiminde olduğu için ters eğik çizgi çift yazılır. API anahtarını dosyaya yazmak yerine `GEMINI_API_KEY` ortam değişkeninde de tutabilirsiniz.

4. `HospitalAutomation.sln` dosyasını Visual Studio'da açın, `HospitalAutomation.UI` projesini başlangıç projesi yapın ve **F5**'e basın. Komut satırından çalıştırmak için:

   ```powershell
   dotnet run --project HospitalAutomation.UI
   ```

Veritabanını elle oluşturmanız gerekmez. İlk açılışta tablolar kurulur; 8 bölüm, 12 doktor, 15 hasta ve bugünün tarihine göre üretilmiş randevular eklenir.

### İlk giriş

Hazır bir kullanıcı adı veya parola yoktur. Uygulama ilk açıldığında **İlk kurulum** penceresi çıkar; yönetici hesabını ve parolasını burada siz belirlersiniz.

![İlk açılışta yönetici hesabının oluşturulması](docs/ekranlar/ilk-kurulum.png)

Herkes kendi parolasını sağ üstteki hesap menüsünden değiştirebilir. Uygulamanın önceki sürümlerini kullandıysanız kayıtlarınız ve hesaplarınız korunur.

### Üye olma

1. Personel, giriş penceresinde **Hesabınız yok mu? Üye olun** yazısına basar ve görevini seçer. Doktor adını listeden bulur, danışma görevlisi yazar.
2. Yönetici, **Kullanıcılar** ekranında **Onay bekliyor** olarak görünen hesabı seçip **Onayla** düğmesine basar. Başvuruyu reddetmek için hesabı siler.
3. Personel, belirlediği kullanıcı adı ve parolayla giriş yapar.

Doktorun listede çıkması için önce **Doktorlar** ekranında kayıtlı olması gerekir. Üye olurken yönetici rolü seçilemez; yeni bir yöneticiyi yalnızca başka bir yönetici ekler. Yönetici isterse hesapları **Kullanıcılar** ekranından kendisi de açabilir; bu hesaplar onay beklemez.

### Setup dosyası oluşturma

Programı Visual Studio olmadan kurmak için setup dosyası üretilebilir. .NET SDK ve [Inno Setup 6](https://jrsoftware.org/isdl.php) gerekir:

```powershell
powershell -ExecutionPolicy Bypass -File kurulum\setup-olustur.ps1
```

Betik `teslim\HastaneOtomasyonu-Setup.exe` dosyasını oluşturur. Sizin `appsettings.json` dosyanız setup'a girmez; SQL Server adı, veritabanı adı ve API anahtarı kurulum sırasında sorulur. Kurulacak bilgisayarda .NET 8 Masaüstü Çalışma Zamanı (veya daha yenisi) ile LocalDB ya da başka bir SQL Server bulunmalıdır.

### Veritabanını sıfırlama

Aşağıdaki komutlar `appsettings.json` dosyasındaki veritabanını **bütün kayıtlarıyla siler**. Uygulama bir sonraki açılışta örnek verilerle yeniden oluşturur.

```powershell
dotnet tool restore
dotnet ef database drop --project HospitalAutomation.DataAccess
```

### Sorun giderme

| Belirti | Çözüm |
| --- | --- |
| "appsettings.json dosyası bulunamadı" | 2. adımı uygulayın ve projeyi yeniden derleyin. |
| "Üyeliğiniz henüz onaylanmadı" | Yöneticinin **Kullanıcılar** ekranında hesabı onaylaması gerekir. |
| "Uygulama başlatılamadı" | SQL Server'ın çalıştığını ve bağlantı dizesindeki sunucu adını kontrol edin. LocalDB için: `sqllocaldb start MSSQLLocalDB` |
| Parola unutuldu | Yönetici, **Kullanıcılar** ekranında hesabı düzenleyip yeni parola verebilir. Tek yöneticinin parolası unutulduysa veritabanında `DELETE FROM Users` çalıştırın: yalnızca giriş hesapları silinir ve uygulama bir sonraki açılışta yönetici hesabını yeniden oluşturur. |
| "Gemini API anahtarı tanımlı değil" | Anahtarı `appsettings.json` dosyasına yazın veya `GEMINI_API_KEY` ortam değişkenini tanımlayıp Visual Studio'yu yeniden açın. |
| Açılışta DevExpress tanıtım penceresi, raporda "For evaluation purposes only" yazısı veya derlemede `DX1000` uyarısı | DevExpress lisansı bu bilgisayarda kayıtlı değildir. Tanıtım penceresi kapatılana kadar uygulama açılmaz; pencere başka bir pencerenin arkasında kalmış olabilir. Kapatınca uygulama normal çalışır. |

## Klavye kısayolları

| Kısayol | İşlem |
| --- | --- |
| `Ctrl+N` | Yeni kayıt |
| `Ctrl+E` | Seçili kaydı düzenle |
| `Ctrl+M` | Seçili randevunun muayenesini aç |
| `F5` | Listeyi yenile |
| `Ctrl+P` | Listeyi yazdır |

## Mimari

Çözüm dört katmandan oluşur. Her katman yalnızca altındakini kullanır; arayüz, veri erişim sınıflarına doğrudan ulaşamaz.

```mermaid
flowchart LR
    UI["HospitalAutomation.UI<br/>ekranlar, grafikler, raporlar"]
    BL["HospitalAutomation.Business<br/>kurallar, üyelik ve yetkiler, Gemini"]
    DA["HospitalAutomation.DataAccess<br/>EF Core, repository, örnek veriler"]
    EN["HospitalAutomation.Entities<br/>varlıklar ve doğrulama"]
    DB[("SQL Server")]
    AI(["Google Gemini API"])

    UI --> BL --> DA --> DB
    BL --> AI
    UI --> EN
    BL --> EN
    DA --> EN
```

| Proje | Sorumluluğu |
| --- | --- |
| [HospitalAutomation.Entities](HospitalAutomation.Entities) | Varlık sınıfları, enum'lar ve alan doğrulamaları. Hiçbir pakete bağımlı değildir. |
| [HospitalAutomation.DataAccess](HospitalAutomation.DataAccess) | `AppDbContext`, Fluent API ayarları, migration, repository sınıfları ve örnek veriler. |
| [HospitalAutomation.Business](HospitalAutomation.Business) | Servisler, hastane kuralları, üyelik, giriş ve yetkiler, merkezî hata yönetimi ve Gemini bağlantısı. |
| [HospitalAutomation.UI](HospitalAutomation.UI) | Giriş ve üyelik pencereleri, DevExpress ekranları, düzenleme pencereleri, grafikler, raporlar ve çizimler. |

ER şeması, sınıf diyagramları ve OOP kavramlarının kodda nerede kullanıldığı: [docs/rapor-ozeti.md](docs/rapor-ozeti.md)

## Güvenlik ve gizlilik

- Bağlantı dizesi ve API anahtarı kodda bulunmaz. `appsettings.json` dosyası `.gitignore` içindedir; depoda yalnızca boş şablon vardır.
- Parolalar saklanmaz; veritabanında yalnızca geri çevrilemeyen özetleri (PBKDF2, her hesap için ayrı tuz) bulunur. Kodda hazır parola yoktur.
- Giriş ekranından yapılan üyelik tek başına erişim sağlamaz: hesap yönetici onaylayana kadar kapalıdır ve üye olurken yönetici rolü seçilemez.
- Yetkiler ekranda ve serviste ayrı ayrı denetlenir. Doktor, başka bir doktorun randevusunu açamaz ve muayenesini değiştiremez; hasta geçmişini yalnızca kendi hastaları için görür.
- Yetkiler uygulamanın içinde geçerlidir; veritabanına doğrudan bağlanabilen kişileri SQL Server'ın kendi izinleri sınırlar.
- API anahtarı adres satırında değil istek başlığında gönderilir ve günlük kayıtlarında gizlenir.
- Gemini'ye hasta adı gönderilmez. Metinlerde geçen T.C. kimlik numarası, telefon ve e-posta gönderilmeden önce maskelenir. Metne elle yazılan adlar maskelenemez; ekranda bu konuda uyarı bulunur.
- Yapay zekâ önerileri tanı yerine geçmez. Hasta özeti, doktor kontrol edip kaydedene kadar saklanmaz.
