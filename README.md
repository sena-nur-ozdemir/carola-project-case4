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
<img width="2304" height="7199" alt="03-Home-Full-Page" src="https://github.com/user-attachments/assets/77d54a73-aeae-426b-a588-4361b1c29650" /><br><br>

<img width="1920" height="3561" alt="02-Fleet-Page-1" src="https://github.com/user-attachments/assets/169ba343-3c7f-4139-8ce7-9e61b4a1d92f" /><br><br>

<img width="1920" height="2708" alt="04-Filtered-Results" src="https://github.com/user-attachments/assets/ce3c63b1-b2e3-4acc-be7b-1f7857d9db39" /><br><br>

<img width="1920" height="2503" alt="05-Booking" src="https://github.com/user-attachments/assets/d6e5681e-3b39-493b-8a25-1dca6cf200e8" /><br><br>

<img width="1920" height="1745" alt="06-Reserved-Dates" src="https://github.com/user-attachments/assets/52c408eb-da48-4f86-b92f-d1dfd3e58e84" /><br><br>

<img width="1920" height="2311" alt="01-BMW-320i" src="https://github.com/user-attachments/assets/ee6bd947-5a99-487c-a4ba-fb22b009ba42" />

</details>

<details>
<summary><b>🤖 2. Carola AI Assistant</b></summary>
    
<img width="780" height="1270" alt="01-Welcome" src="https://github.com/user-attachments/assets/20a7ffdd-ef74-4535-bc3d-05c6a22cacfb" /><br><br>

<img width="780" height="1270" alt="03-Family-Trip-1" src="https://github.com/user-attachments/assets/4135f195-ea1a-48b2-8fb5-1e8fab7f2345" /><br><br>

<img width="780" height="1270" alt="03-Family-Trip-2" src="https://github.com/user-attachments/assets/ab245007-5660-4a7e-a272-7bb919bc6be3" /><br><br>

<img width="780" height="1270" alt="04-Three-Day-Price-1" src="https://github.com/user-attachments/assets/90e4ce78-780b-47a9-a445-63a55350044a" /><br><br>

<img width="780" height="1270" alt="05-Availability-Check" src="https://github.com/user-attachments/assets/a9453e41-4742-4b8f-b93b-55f905c77f12" /><br><br>

<img width="780" height="1270" alt="06-Istanbul-Alternatives-1" src="https://github.com/user-attachments/assets/675857b1-94a7-4bfe-a88b-3354015b8d81" /><br><br>

<img width="780" height="1270" alt="06-Istanbul-Alternatives-2" src="https://github.com/user-attachments/assets/b1dd5683-74cc-444d-9749-c0f000284027" /><br><br>

<img width="780" height="1270" alt="06-Istanbul-Alternatives-3" src="https://github.com/user-attachments/assets/e3ed64b1-7bad-4204-b66a-860f963007be" /><br><br>

<img width="780" height="1270" alt="07-Coupon-Guide" src="https://github.com/user-attachments/assets/c8befe35-4b9d-416a-ab77-35d2c1e5f20a" />

</details>

<details>
<summary><b>🪪 3. OCR ve Rezervasyon Süreci</b></summary>
    
<img width="1920" height="2488" alt="01-Driver-Document-Upload" src="https://github.com/user-attachments/assets/d396d25f-457d-43de-bdf3-f356dc9adaa1" /><br><br>

<img width="1920" height="2034" alt="02-OCR-Extracted-Details" src="https://github.com/user-attachments/assets/1f61f57f-81da-4a98-ae27-cdcec37b81da" /><br><br>

<img width="1920" height="1304" alt="03-Booking-Received" src="https://github.com/user-attachments/assets/dbfc0812-9c34-4fd1-92e7-e79a65b16f81" /><br><br>

<img width="2300" height="1250" alt="04-Admin-Pending-Approval" src="https://github.com/user-attachments/assets/c6203eb3-3e3f-4fe5-aa8b-47c60007f932" />

</details>

<details>
<summary><b>📧 4. SMTP E-posta ve %30 Kupon Sistemi</b></summary>
<img width="2300" height="1766" alt="05-Admin-Approval-and-Active-Coupon" src="https://github.com/user-attachments/assets/ca466115-7e72-4c61-b93b-605f0b92acdc" /><br><br>

<img width="1920" height="2133" alt="01-Booking-Confirmation-and-Coupon" src="https://github.com/user-attachments/assets/f7daffeb-91a9-4e38-94d5-e00f7eba6f39" /><br><br>

<img width="1920" height="2583" alt="06-Apply-30-Percent-Coupon" src="https://github.com/user-attachments/assets/003ac9f5-8a61-4101-bc66-14c7fe4c83c8" /><br><br>

<img width="1920" height="2246" alt="07-Discounted-Booking-Review" src="https://github.com/user-attachments/assets/9c2f49d2-43d3-4819-9cb6-127c69d3b96c" /><br><br>

<img width="1920" height="1304" alt="08-Second-Booking-Received" src="https://github.com/user-attachments/assets/1dba4cef-51cb-4195-84e1-eca7e8058039" /><br><br>

<img width="2300" height="1730" alt="09-Admin-Reserved-Coupon-and-Discount" src="https://github.com/user-attachments/assets/5a032f90-14d2-451d-8dbb-7e1873616990" />


</details>

<details>
<summary><b>🛡️ 5. Admin Paneli ve Yönetim Ekranları</b></summary>
    
### Yönetim Paneli - Genel Bakış

<img width="1920" height="1793" alt="01-Dashboard" src="https://github.com/user-attachments/assets/f8be2544-f964-4f86-813a-9439cf0ea1aa" />

### Araç ve Katalog Yönetimi

<img width="1920" height="2154" alt="01-Cars" src="https://github.com/user-attachments/assets/b8b75a46-01fa-4942-9aff-b1d2e19580a8" /><br><br>

<img width="1920" height="1350" alt="02-Create-Car" src="https://github.com/user-attachments/assets/f2de1a85-6f43-4f32-9904-00200c9d72a0" /><br><br>

<img width="1920" height="1355" alt="03-Edit-Car" src="https://github.com/user-attachments/assets/46d378b3-8223-4e90-981f-03710c5799be" /><br><br>

<img width="1920" height="1290" alt="01-Categories" src="https://github.com/user-attachments/assets/a874b8a7-23d0-4b75-b434-df3cd405d71f" /><br><br>

<img width="1920" height="1250" alt="03-Edit-Category" src="https://github.com/user-attachments/assets/4c68befa-2ac6-471c-b760-35c99acdc864" /><br><br>

<img width="2304" height="1577" alt="01-Admin-Brands" src="https://github.com/user-attachments/assets/5223e533-f425-4f52-bb44-9527e3a6dd89" /><br><br>

<img width="2304" height="1440" alt="02-Edit-Brand-BMW" src="https://github.com/user-attachments/assets/ad20d5c3-aaa5-4362-b33b-479b9ea28437" /><br><br>

<img width="1920" height="1250" alt="01-Car-Reviews" src="https://github.com/user-attachments/assets/495662ad-c5ef-480b-a9b2-84e5e7d3e78c" /><br><br>

<img width="1920" height="1250" alt="03-Edit-CarReview" src="https://github.com/user-attachments/assets/31419cfe-0198-4feb-a6ce-3eeedf9c8164" />

### Rezervasyon Yönetimi

<img width="2300" height="1730" alt="01-Reservations" src="https://github.com/user-attachments/assets/4d5d92ca-e8db-4595-ae82-aa06a38aeda2" /><br><br>

<img width="2300" height="1250" alt="03-Approved-Bookings" src="https://github.com/user-attachments/assets/b550688d-9188-4cbf-bcf8-12b93b4d8910" />

### Lokasyon ve Şube Yönetimi

<img width="1920" height="1250" alt="01-Locations" src="https://github.com/user-attachments/assets/7857fcb5-65e3-4218-be5c-5e929af8ee91" /><br><br>

<img width="1920" height="1250" alt="03-Edit-Location" src="https://github.com/user-attachments/assets/b65d76c3-a9e6-47f0-9506-4fb4852d3412" /><br><br>

<img width="1920" height="1251" alt="01-Branches" src="https://github.com/user-attachments/assets/cd42d932-6afe-4de2-bc81-2e012ba574fb" /><br><br>

<img width="1920" height="1250" alt="03-Edit-Branch" src="https://github.com/user-attachments/assets/661c6e12-e40c-4d90-ac69-48747dce9207" />

### Site İçerik Yönetimi

<img width="1920" height="1258" alt="01-Slider" src="https://github.com/user-attachments/assets/fcdfb76e-069d-4047-b97e-0c60a7fc8a98" /><br><br>

<img width="1920" height="1250" alt="03-Edit-Slider" src="https://github.com/user-attachments/assets/88d7df46-cbc7-48d8-8005-e146489c09dd" /><br><br>

<img width="1920" height="1250" alt="01-We-Are-the-Best" src="https://github.com/user-attachments/assets/44715ba7-6489-41e2-9bae-219577904741" /><br><br>

<img width="1920" height="1250" alt="03-Edit-WhyChooseUs" src="https://github.com/user-attachments/assets/cd9bd756-8b9b-4dea-a2d1-ba503dd45ea9" /><br><br>

<img width="1920" height="1250" alt="01-Site-Settings" src="https://github.com/user-attachments/assets/210d2ddb-976d-48d3-978b-fe4b73b3e49a" />

</details>

---

## 🎓 Eğitim

M&Y Yazılım Eğitim Akademi’nin **.NET Full Stack Bootcamp** programında öğrendiğim katmanlı mimariyi bu projede araç kiralama sürecine uyguladım. Eğitim boyunca bilgi ve deneyimlerini bizlerle paylaşan **Murat Yücedağ** hocama teşekkür ederim.

---

## 👩‍💻 Geliştirici

**Sena Nur Özdemir** — [GitHub Profilim](https://github.com/sena-nur-ozdemir)
