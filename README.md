# 🚗 Carola – Yapay Zeka Destekli Araç Kiralama ve Rezervasyon Yönetim Sistemi | Bootcamp Case #4

**Carola**, M&Y Yazılım Eğitim Akademi bünyesinde Murat Yücedağ eğitmenliğinde katıldığım **.NET Full Stack Bootcamp** kapsamında geliştirdiğim **4. Case projemdir.**

Bu projede **ASP.NET Core MVC**, **Entity Framework Core** ve **SQL Server** kullanarak araç aramadan rezervasyon onayına, ehliyet bilgilerinin okunmasından indirim kuponunun bir sonraki kiralamada kullanılmasına kadar araç kiralama sürecini uçtan uca ele aldım. Kullanıcı arayüzünü ve admin panelini İngilizce hazırladım.

Kullanıcı arayüzü ve admin paneli **responsive tasarım** sayesinde mobil, tablet ve masaüstü ekranlara uyum sağlıyor. Carola’yı eğitim ve portföy amacıyla geliştirdim. Uygulama kiralama tutarını ve indirimleri hesaplıyor, gerçek ödeme almıyor.

## 🎯 Projenin Amacı

Carola’yı geliştirirken üzerinde en çok durduğum konu, aynı iş kurallarını uygulamanın farklı noktalarında tutarlı şekilde çalıştırmaktı. Örneğin kullanıcı bir aracı listede müsait gördükten sonra başka biri aynı tarihler için rezervasyon oluşturabilir. Bu nedenle müsaitliği hem arama sırasında hem de rezervasyon kaydedilirken kontrol ettim. Yapay zekâ asistanının araç önerilerinde de aynı servislerden yararlandım.

## 🚀 Proje Özellikleri

### 🔎 Kullanıcı Arayüzü ve Araç Arama

- Ana sayfada dinamik slider, araç kategorileri, **We Are the Best** alanı, son eklenen 6 araç, öne çıkan markalar ve hizmet verilen şubeler yer alıyor.
- Kullanıcılar araçları alış ve dönüş tarihlerine, teslim şubesine, markaya, kategoriye, koltuk sayısına ve günlük fiyat aralığına göre filtreleyebiliyor.
- Sayfalı araç listesinde seçilen tarihlerde dolu olan araçlar eleniyor. Araç detayında teknik özellikler, günlük ücret, şube bilgisi ve yalnızca yayına alınan yorumlar gösteriliyor.
- Kullanıcı seçtiği tarihleri rezervasyon ekranına taşıyabiliyor. Kiralama süresi ve toplam tutar sunucuda hesaplanıyor.

### 🪪 Tesseract OCR ile Belge Okuma

Rezervasyon sırasında kullanıcı ehliyet görselini veya kimlik görseliyle birlikte aynı kişiye ait ehliyet görselini yükleyebiliyor. **Tesseract OCR** ile ad, soyad, doğum tarihi, ehliyet veriliş tarihi ve ehliyet sınıfı yerel olarak okunuyor.

Okunan bilgiler kullanıcıya salt okunur bir önizlemede gösteriliyor. Bilgiler eksikse veya iki belgedeki kimlik bilgileri uyuşmuyorsa kullanıcıdan görselleri yeniden yüklemesi isteniyor. Önizleme 15 dakika geçerli ve tek kullanımlık.

> OCR, belge üzerindeki metni okur. Belgenin gerçekliğini veya ehliyetin geçerliliğini doğrulamaz. Demo için yalnızca kurgu bilgiler içeren PNG veya JPEG görseller kullanın. Dosya başına üst sınır 5 MB’tır.

### 📅 Rezervasyon, E-posta ve Kupon Yönetimi

1. Kullanıcı bilgilerini kontrol edip talebini gönderdiğinde rezervasyon **Pending Approval** durumuyla admin paneline düşüyor.
2. Yönetici onay verdiğinde bir sonraki kiralamada kullanılabilecek, **30 gün geçerli ve tek kullanımlık %30 indirim kuponu** oluşturuluyor.
3. SMTP ile araç bilgilerini, kiralama tarihlerini, toplam tutarı ve kupon görselini içeren bir teklif e-postası gönderiliyor. Yönetici gönderim durumunu panelden takip edebiliyor.
4. İkinci rezervasyonda kupon kodu ve e-posta adresiyle indirim önizlenebiliyor. Kayıt sırasında sürücünün adı, soyadı ve doğum tarihi de kontrol ediliyor.

**Örnek kiralama** — Demo ortamında günlük ücreti 2.250 TL olan bir aracı 3 gün için seçtim. Kupon uygulandığında 6.750 TL tutarındaki kiralamaya 2.025 TL indirim yansıdı ve ödenecek tutar **4.725 TL** oldu.

Rezervasyon beklemedeyken kupon başka bir işlemde kullanılamıyor. İndirimli rezervasyon reddedilir veya iptal edilirse koşulları hâlâ sağlayan kupon yeniden kullanılabiliyor. Kuponu kazandıran ilk rezervasyon iptal edilirse ilgili kupon pasif hâle geliyor.

### 🤖 Carola AI Assistant

Kullanıcının araç seçimine yardımcı olmak için **Ollama** üzerinden yerel olarak çalışan **Qwen3 4B** modelini projeye entegre ettim.

> Find an automatic car for a family of 5 in Antalya under 2000 TRY per day.

Bu örnekte model, kullanıcının aile seyahati gibi ihtiyaçlarını yorumluyor. Uygulama şehir, şube, marka, model, yakıt, vites, koltuk sayısı ve bütçe tercihlerini filodaki araçlarla eşleştiriyor. Tarih seçildiğinde müsaitlik ve tahmini toplam ücret rezervasyon servisinden alınıyor.

- Öneri kartlarında araç görseli, şube, günlük ücret ve varsa toplam tutar yer alıyor. Kullanıcı karttan araç detayına veya rezervasyon sayfasına geçebiliyor.
- Asistan, rezervasyon adımlarını, belge yüklemeyi ve kupon kullanımını açıklayabiliyor. Tarih belirtilmediğinde kesin müsaitlik bilgisi vermiyor.
- Modelin doğrudan veritabanı erişimi yok. Asistan rezervasyon oluşturmuyor veya kayıt değiştirmiyor. Belge görselleri OCR akışında işleniyor ve modele gönderilmiyor.

### 🖥️ Admin Paneli

| Modül | Yönetilen işlemler |
| --- | --- |
| Dashboard | Araç ve rezervasyon istatistikleri, onaylanan rezervasyonların toplam tutarı, teklif e-postaları ve son kayıtlar |
| Cars, Categories, Brands | Araç bilgileri, fiyatlar, kategoriler, markalar, bakım ve yayın durumu |
| Locations, Branches | Şehirler, teslim şubeleri ve araçların şubelerle ilişkilendirilmesi |
| Bookings | Duruma göre filtreleme, onay, ret, iptal, tamamlama ve teklif gönderimini takip etme |
| Slider, We Are the Best | Ana sayfadaki slaytların ve hizmet avantajlarının yönetimi |
| Site Settings | Site adı, logo, footer açıklaması, iletişim bilgileri, sosyal medya bağlantıları ve telif metni |
| Car Reviews | Araç bazlı manuel yorum ekleme, puanlama, taslak düzenleme, onaylama ve yayından kaldırma |

## 🧩 N Katmanlı Mimari

| Katman | Sorumluluğu |
| --- | --- |
| [Carola.EntityLayer](Carola.EntityLayer) | Entity sınıfları, enum’lar, rezervasyon talebi, fiyat teklifi ve kupon modelleri |
| [Carola.DataAccessLayer](Carola.DataAccessLayer) | DbContext, EF Core sorguları, DAL sınıfları, ilişkiler, indeksler ve migration dosyaları |
| [Carola.BusinessLayer](Carola.BusinessLayer) | Servis arayüzleri, Manager sınıfları, iş kuralları, OCR ve araç öneri süreci |
| [Carola.WebUI](Carola.WebUI) | MVC Controller’ları, Admin Area, Razor View, ViewComponent, Partial View, SMTP ve Ollama bağlantıları |

Bağımlılıkları ASP.NET Core’un **Dependency Injection** mekanizmasıyla yönettim. Ana sayfa, footer ve araç yorumları için toplam 9 ViewComponent kullandım. Tekrarlanan rezervasyon özetini Partial View ile paylaştım.

Eşzamanlı rezervasyonlarda çakışma kontrolünü ve kayıt işlemini aynı veritabanı işlemi içinde gerçekleştirdim. Aynı kuponun birden fazla aktif rezervasyonda kullanılmasını engellemek için SQL Server’da filtreli benzersiz indeks kullandım.

## 🛠️ Kullanılan Teknolojiler

- **Backend** — C#, .NET 8, ASP.NET Core MVC, LINQ
- **Veri yönetimi** — Microsoft SQL Server, Entity Framework Core 8, Code First, Migrations
- **Arayüz** — Razor, HTML, CSS, Bootstrap, JavaScript, jQuery
- **Belge okuma ve yapay zekâ** — Tesseract OCR, Ollama, Qwen3 4B
- **E-posta** — System.Net.Mail, SMTP
- **Güvenlik** — Cookie Authentication, rol bazlı yetkilendirme, antiforgery ve istek sıklığı sınırlama

## ⚙️ Kurulum

### 1. Projeyi indirin

.NET 8 SDK, SQL Server veya Windows’ta SQL Server LocalDB ve EF Core 8 ile uyumlu `dotnet-ef` aracı gerekir. Aşağıdaki komutlar PowerShell içindir.

```powershell
git clone https://github.com/sena-nur-ozdemir/carola-project-case4.git
Set-Location carola-project-case4
dotnet restore
dotnet build
```

### 2. Yerel ayarları tanımlayın

Yeni kurulumda [appsettings.example.json](appsettings.example.json) dosyasını örnek alarak yerel ayar dosyasını oluşturun. Mevcut ayar dosyanız varsa bu adımı atlayın.

```powershell
if (-not (Test-Path Carola.WebUI/appsettings.json)) {
    Copy-Item appsettings.example.json Carola.WebUI/appsettings.json
}
```

Visual Studio’da **Carola.WebUI → Manage User Secrets** bölümünden aşağıdaki anahtarları kendi geliştirme ortamınıza göre tanımlayın. Alternatif olarak `dotnet user-secrets` kullanabilirsiniz.

| Anahtar | Değer |
| --- | --- |
| `ConnectionStrings:CarolaConnection` | Kendi SQL Server örneğinize ve yeni geliştirme veritabanınıza ait bağlantı dizesi |
| `AdminAuth:Username` | Belirlediğiniz yönetici kullanıcı adı |
| `AdminAuth:Password` | En az 12 karakterlik yönetici parolası |
| `OfferMail:Mode` | İlk çalıştırmada `Preview` |

### 3. Veritabanını hazırlayın

Hedef veritabanını kontrol ettikten sonra yeni geliştirme veritabanına projedeki mevcut migration’ları uygulayın.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project Carola.DataAccessLayer --startup-project Carola.WebUI
```

### 4. OCR, yapay zekâ ve e-posta ayarlarını tamamlayın

- **Tesseract OCR** için Türkçe ve İngilizce dil verilerini kurun. Uygulama Windows’taki standart kurulum yolunu veya PATH üzerindeki `tesseract` komutunu kullanır. Gerekirse `Ocr:Executable` ile konumu belirtin. Varsayılan dil ayarı `Ocr:Languages` için `tur+eng` değeridir.
- **AI Assistant** için Ollama’yı kurup `ollama pull qwen3:4b` komutuyla modeli indirin. Ollama’nın `http://127.0.0.1:11434` adresinde çalıştığından emin olun. Asistan için bulut API anahtarı gerekmez.
- **E-posta önizlemesi** Development ortamında `Preview` moduyla çalışır. Teklif dosyaları Windows’ta `%LOCALAPPDATA%\Carola\MailPreview` klasörüne yazılır. Gerçek gönderim için `OfferMail` altında `Host`, `Port`, `From`, `Username` ve `Password` değerlerini User Secrets üzerinden tanımlayıp `Mode` değerini `Smtp` olarak ayarlayın.

### 5. Uygulamayı çalıştırın

```powershell
dotnet run --project Carola.WebUI --launch-profile https
```

- [Kullanıcı arayüzü](https://localhost:7233/)
- [Admin girişi](https://localhost:7233/Admin/Account/Login)

İlk kurulumda **Dashboard → Add demo data** ile örnek araçları, markaları, kategorileri, lokasyonları, şubeleri ve ana sayfa içeriklerini ekleyebilirsiniz. Bu seçenek yalnızca Development ortamında görünür.

## 🧪 Kontroller

```powershell
dotnet run --project tests/Carola.Checks
```

[Carola.Checks](tests/Carola.Checks/Program.cs) ile belge alanlarının eşleşmesi, tarih ve fiyat kontrolleri, rezervasyon durumları, kupon kuralları ve asistan filtreleri için 121 çevrimdışı kontrol çalıştırılabilir. Bu kontroller veritabanına kayıt yazmaz ve e-posta göndermez.

Gerçek model bağlantısını, OCR ile rezervasyon oluşturmayı, onay e-postasının teslimini ve kuponun ikinci rezervasyonda kullanılmasını ayrıca uygulama üzerinden doğruladım.

> Yerel ayarlar, yönetici ve SMTP parolaları, veritabanı yedekleri, e-posta çıktıları ve kişisel belgeler depoya dahil edilmemiştir.

---

## 📸 Proje Ekran Görüntüleri

<details>
<summary><b>🚗 1. Ana Sayfa ve Araç Kataloğu</b></summary>

</details>

<details>
<summary><b>🤖 2. Carola AI Assistant</b></summary>

</details>

<details>
<summary><b>🪪 3. OCR ve Rezervasyon Süreci</b></summary>

</details>

<details>
<summary><b>📧 4. SMTP E-posta ve %30 Kupon Sistemi</b></summary>

</details>

<details>
<summary><b>🛡️ 5. Admin Paneli ve Yönetim Ekranları</b></summary>

</details>

---

## 🎓 Eğitim

M&Y Yazılım Eğitim Akademi’nin **.NET Full Stack Bootcamp** programında öğrendiğim katmanlı mimariyi bu projede araç kiralama sürecine uyguladım. Eğitim boyunca bilgi ve deneyimlerini bizlerle paylaşan **Murat Yücedağ** hocama teşekkür ederim.

---

## 👩‍💻 Developer

**Sena Nur Özdemir** — [GitHub Profilim](https://github.com/sena-nur-ozdemir)
