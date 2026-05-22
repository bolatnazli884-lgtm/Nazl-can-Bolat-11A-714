# Dilek Kutusu ve Okul İtiraf Sayfası

Bu proje, öğrencilerin okul yönetimine dilek, şikayet ve itiraflarını iletebildiği, idarenin ise bunları inceleyip yanıtlayabildiği profesyonel bir web uygulamasıdır. **.NET 8 MVC** kullanılarak geliştirilmiştir.

## 🚀 Proje Özellikleri

- **Güvenli Kullanıcı ve Rol Yönetimi:** ASP.NET Core Identity altyapısı kullanılarak "Admin" ve "Student" (Öğrenci) rolleri oluşturulmuştur.
- **İlişkili Veritabanı (4 Tablo):**
  1. `AspNetUsers` (Kullanıcılar / Öğrenciler / İdare)
  2. `Categories` (Kategoriler)
  3. `ComplaintWishes` (Dilek ve Şikayetler)
  4. `AdminResponses` (İdare Yanıtları)
- **Öğrenci Paneli:** Öğrenciler, diledikleri kategoride (Eğitim, Sosyal Aktiviteler vb.) anonim veya isimleriyle dileklerini iletebilir, durumlarını (Bekliyor/Onaylandı) ve idarenin verdiği yanıtları görebilirler.
- **Admin (İdare) Paneli:** İdare, tüm iletileri görebilir, uygunsuz olanları filtreleyebilir, onaylayabilir, yeni kategoriler ekleyebilir ve öğrencilere yanıt yazabilir.
- **Profesyonel Tasarım:** Modern, sade, Bootstrap 5 destekli ve "Inter" Google Font kullanılarak geliştirilmiş bir arayüz. Responsive (mobil uyumlu) yapı.
- **Somee.com Uyumluluğu:** Proje, MS SQL Server veya SQLite veritabanı ile problemsiz çalışacak şekilde yapılandırılmıştır. (Şu an SQLite aktif, EntityFrameworkCore.SqlServer yüklenerek Somee.com üzerindeki veritabanına bağlanabilir).

## 🛠 Kullanılan Teknolojiler
- .NET 8
- ASP.NET Core MVC
- Entity Framework Core (SQLite)
- ASP.NET Core Identity (Authentication & Authorization)
- Bootstrap 5 & Custom CSS

## ⚙️ Kurulum ve Çalıştırma
1. Projeyi bilgisayarınıza indirin.
2. Klasör dizininde terminal (veya Komut İstemcisi) açın.
3. Uygulamayı derlemek ve çalıştırmak için aşağıdaki komutu girin:
   ```bash
   dotnet run --project DilekKutusuApp
   ```
4. Tarayıcınızdan `http://localhost:5000` (veya console'da belirtilen porta) giderek uygulamaya erişebilirsiniz.

### Varsayılan Hesaplar
Veritabanı oluşturulduğunda sistem otomatik olarak bir Admin hesabı oluşturur:
- **Email:** `admin@okul.com`
- **Şifre:** `Admin123`

Sisteme bu bilgilerle giriş yapıp üst menüden **Admin Panel** sekmesine erişebilirsiniz.

## 📸 Ekran Görüntüleri
*(Somee.com'da yayınlandıktan sonra uygulamanızın ekran görüntülerini buraya ekleyebilirsiniz)*

- **Ana Sayfa:** `[Ana Sayfa Ekran Görüntüsü]`
- **Öğrenci Dilek Girişi:** `[Öğrenci Paneli Ekran Görüntüsü]`
- **Admin Yanıt Paneli:** `[Admin Paneli Ekran Görüntüsü]`

## 🌍 Canlı Yayın Linki (Somee.com)
*Uygulama yayına alındığında link buraya eklenecektir:* `http://[kullaniciadiniz].somee.com`
