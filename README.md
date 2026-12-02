# 🌿 Organik Çiftlik (Organi) — Design Pattern Tabanlı E-Ticaret Platformu

**Organik Çiftlik (Organi)**, doğal ve sertifikalı organik tarım ürünlerinin satışını gerçekleştiren; yazılım mimarisinde **Design Pattern (Tasarım Desenleri)** prensiplerini merkeze alan, ASP.NET Core MVC tabanlı uçtan uca bir e-ticaret web uygulamasıdır.

Proje; hem son kullanıcıya yönelik akıcı bir alışveriş deneyimi hem de işletme yöneticilerine yönelik kapsamlı bir yönetim paneli sunarken, iş kurallarını doğrudan controller katmanına gömmek yerine sürdürülebilir ve genişletilebilir tasarım desenleriyle çözmeyi hedefler.

---

## 🛠️ Kullanılan Teknolojiler

- **Backend:** C#, .NET / ASP.NET Core MVC
- **Veri Erişimi & ORM:** Entity Framework Core (Code First)
- **Veritabanı:** Microsoft SQL Server
- **Oturum Yönetimi:** ASP.NET Core Session (`UserId`, `UserFullName`)
- **Frontend:** Razor Views, HTML5, CSS3, Bootstrap 5, Bootstrap Icons, JavaScript
- **Mimari Yaklaşım:** Repository Pattern, Unit of Work, Strategy, Chain of Responsibility, Observer

---

## 🧩 Projede Kullanılan Design Pattern'ler ve Uygulama Detayları

Bu projede tasarım desenleri yalnızca teorik örnekler olarak değil, gerçek e-ticaret iş kurallarını yönetmek amacıyla aktif olarak kullanılmıştır:

### 1. Repository Pattern & Unit of Work (`DesignPatterns/UnitOfWork`)
- **Amacı:** Veri erişim mantığını iş katmanından soyutlamak ve tek bir iş süreci içinde birden fazla tabloda yapılan değişiklikleri atomik (bütünlüklü) olarak yönetmek.
- **Projede Nasıl Kullanıldı?**
  - Tüm varlıklar için ortak CRUD operasyonları `IGenericRepository<T>` üzerinden standartlaştırıldı; ürün ve sepet gibi özel sorgu gerektiren alanlar için `ProductRepository` ve `CartItemRepository` özelleştirildi.
  - **Sipariş Tamamlama (`CompleteOrder`) Süreci:** Kullanıcı sepetini onayladığında;
    1. `Order` ve `OrderItem` kayıtları oluşturulur,
    2. Satın alınan ürünlerin stok miktarları (`Product.Stock`) tam sayı bazında düşürülür,
    3. Kullanıcının aktif sepet kalemleri (`CartItems`) temizlenir.
  - Tüm bu adımlar tek bir `_unitOfWork.SaveAsync()` çağrısı altında birleştirilerek veri tutarsızlığı (örneğin stok düşüp siparişin oluşmaması gibi durumlar) engellenmiştir.

### 2. Strategy Pattern (Dinamik Fiyatlandırma ve İndirim Hesaplama)
- **Amacı:** Farklı ürün özelliklerine ve sipariş miktarlarına göre değişen fiyat hesaplama algoritmalarını birbirinden bağımsız stratejiler olarak yönetmek.
- **Projede Nasıl Kullanıldı?**
  - Sepet ve sipariş özetinde birim fiyat üzerinden iki temel indirim stratejisi dinamik olarak uygulanır:
    - **Organik Sertifika İndirimi (%15):** `IsOrganic == true` olan sertifikalı organik ürünlerde birim fiyat üzerinden otomatik **%15** indirim uygulanır.
    - **Toplu Alım / Stok İndirimi (%20):** Tek kalemde **50 birim ve üzeri** (`Quantity >= 50`) yapılan alımlarda ek **%20** toplu alım indirimi devreye girer.
  - Bu yapı sayesinde yeni bir kampanya veya sezon indirimi eklendiğinde mevcut sepet/sipariş akışını bozmadan yeni bir strateji sınıfı sisteme dahil edilebilir.

### 3. Chain of Responsibility Pattern (`DesignPatterns/ChainOfResponsibility`)
- **Amacı:** Bir nesnenin doğrulanma adımlarını birbirine bağlı bağımsız halkalara bölerek sorumluluğu tek bir metodun içine yığmamak.
- **Projede Nasıl Kullanıldı?**
  - Admin panelinden yeni ürün ekleme ve güncelleme işlemlerinde ürün verileri ardışık doğrulama zincirinden (`ProductValidationChain`) geçirilir:
    1. **`ProductNameValidator`:** Ürün adının boş olmaması ve geçerli formatta girilmesi,
    2. **`ProductPriceValidator`:** Ürün fiyatının sıfırdan büyük ve tutarlı olması,
    3. **`ProductStockValidator`:** Stok miktarının negatif olmaması ve tam sayı (`int`) kuralına uyması,
    4. **`ProductUnitValidator`:** Ölçü biriminin (`Kg`, `Adet`, `Demet`, `Litre`, `Koli`, `Kavanoz`) tanımlı olması.
  - Zincirdeki herhangi bir halka kuralı ihlal ettiğinde süreç o noktada durdurulur ve ilgili hata mesajı kullanıcıya döner; tüm halkalar onay verirse kayıt işlemi gerçekleşir.

### 4. Observer Pattern (`DesignPatterns/Observer`)
- **Amacı:** Sistemde gerçekleşen önemli olayları (event) dinleyen bileşenlere (loglama, bildirim, mail vb.) ana iş akışını kilitlemeden haber vermek.
- **Projede Nasıl Kullanıldı?**
  - Ürün ekleme, stok değişimi veya sipariş oluşturma gibi kritik aksiyonlar tetiklendiğinde kayıtlı gözlemcilere (Observer) otomatik bildirim gönderilir.
  - Böylece log tutma veya bilgilendirme işlemleri controller bağımlılığı olmadan modüler biçimde yürütülür.

---

## 🚀 Öne Çıkan Uygulama Özellikleri

### 🛒 Vitrin & Müşteri Deneyimi
- **Kategori Bazlı Filtreleme:** Organik Meyveler, Taze Sebzeler, Yeşillik & Otlar, Süt & Kahvaltılık, Bakliyat & Tahıllar ve Zeytinyağı & Doğal Soslar kategorilerinde hızlı filtreleme.
- **Tam Sayı (`int`) Miktar Kontrolü:** Ürün ekleme modalında ve sepet güncellemelerinde ondalıklı karmaşayı önleyen, stok sınırına duyarlı tam sayı miktar seçimi.
- **Oturum Bazlı Sepet & Sipariş Yönetimi:** Giriş yapmamış kullanıcılar için korumalı sepet aksiyonları; giriş yapan kullanıcılar için anlık indirim hesaplamalı sepet ve **Geçmiş Siparişlerim** ekranı.
- **Kurumsal İçerik Alanları:** Hakkımızda modalı, aktif blog yazıları ve müşteri yorumları vitrini.

### 🛡️ Yönetim Paneli (Admin Panel)
- **Ürün & Fiyat Yönetimi (`AdminProduct`):** Chain of Responsibility doğrulamalı ürün ekleme, güncelleme, stok/organik durumu yönetimi ve silme.
- **Kategori Yönetimi (`AdminCategory`):** Kategori ekleme, düzenleme ve bağlı ürün kontrolü ile güvenli silme.
- **Kullanıcılar & Sipariş Özeti (`AdminAppUser`):** Müşteri şifrelerini hiçbir katmanda dışarı sızdırmayan güvenli DTO/ViewModel yapısı; her müşteri satırının altında **açılır-kapanır (`collapse`)** geçmiş sipariş ve kalem detayları.
- **Blog Yönetimi (`AdminBlog`):** Blog içeriklerinin oluşturulması, güncellenmesi, aktif/pasif durum yönetimi ve silinmesi.
- **Müşteri Yorumları (`AdminTestimonial`):** Yorum ekleme, düzenleme ve veri kaybını önlemek amacıyla silme yerine **pasife alma (`IsActive = false`)** kontrolü.

---

## ⚙️ Kurulum ve Çalıştırma


# <img width="1917" height="1078" alt="Layout1" src="https://github.com/user-attachments/assets/a66a95b9-74a3-442b-b1b4-8996d3746abb" />

# <img width="1917" height="1078" alt="Layout2" src="https://github.com/user-attachments/assets/6832c847-6292-48bd-bbea-96934fabae14" />

# <img width="1917" height="1078" alt="Layout3" src="https://github.com/user-attachments/assets/601a3d42-9228-4c02-b75f-9e1ecadd2d36" />

# <img width="1917" height="1078" alt="Layout4" src="https://github.com/user-attachments/assets/c65fe03d-199f-4786-b2b6-4161c023312b" />

# <img width="1917" height="1078" alt="Layout5" src="https://github.com/user-attachments/assets/6c1471b6-d305-4d34-bf4f-a03e6a044394" />

# <img width="1917" height="1078" alt="Layout6" src="https://github.com/user-attachments/assets/2d20033e-3a45-48fb-a5ed-0ac3fb0b24af" />

# <img width="1917" height="1078" alt="Layout7" src="https://github.com/user-attachments/assets/26bffd0a-51c7-4b60-b769-cd71d3d5daf7" />

# <img width="1917" height="1078" alt="Layout8" src="https://github.com/user-attachments/assets/bb6d54dd-f8ef-4514-bd72-e52f9e5ff7b9" />

# <img width="1917" height="1078" alt="Layout9" src="https://github.com/user-attachments/assets/3787852a-dc62-4829-b9b7-70c4ba6fbaa6" />

# <img width="1917" height="1078" alt="Layout10" src="https://github.com/user-attachments/assets/8757ba03-f53e-4afe-a857-4f0929e27633" />

# <img width="1917" height="1078" alt="Layout11" src="https://github.com/user-attachments/assets/2dc493cb-0caf-484f-9604-5b14becb38e1" />

# <img width="1917" height="1078" alt="Layout12" src="https://github.com/user-attachments/assets/96c76d06-599f-4fef-bee8-24949544d334" />

# <img width="1917" height="1078" alt="Login" src="https://github.com/user-attachments/assets/078b4ac9-17a9-41e3-8441-b8d1ad6d73e9" />

# <img width="1917" height="1078" alt="Sepet" src="https://github.com/user-attachments/assets/c539a59b-a47c-45aa-b571-b5bfded1d499" />

# <img width="1917" height="1078" alt="GeçmişŞiparişlerim" src="https://github.com/user-attachments/assets/d00a8fdd-709b-4ee5-baf0-fef6bbf43de2" />

# <img width="1396" height="918" alt="organimail" src="https://github.com/user-attachments/assets/4a729df4-6a04-47c1-a8e9-781bc5cbd8fd" />

# <img width="1917" height="1078" alt="ProductList1" src="https://github.com/user-attachments/assets/efb12448-9d23-40de-a427-c1c060e52b31" />

# <img width="1917" height="1078" alt="ProductList2" src="https://github.com/user-attachments/assets/789e0824-cb48-497b-a008-e38449b2120a" />

# <img width="1917" height="1078" alt="User Order" src="https://github.com/user-attachments/assets/baca072d-0587-4a80-8a7d-3d50d62d779c" />

# <img width="1917" height="1078" alt="Testimonial" src="https://github.com/user-attachments/assets/dcdac541-2086-49cf-8b60-ca7039a03b8b" />

# <img width="1917" height="1078" alt="Blog" src="https://github.com/user-attachments/assets/91bbc44d-4cd3-4b0e-a9cd-ac7254f1f095" />

# <img width="1917" height="1078" alt="CategoryList" src="https://github.com/user-attachments/assets/dbc16de0-99b8-4917-9002-f11deba3f460" />
