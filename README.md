# 🚚 KargoGO Otomasyon Sistemi

KargoGO, Görsel Programlama dersi kapsamında C# Windows Forms
ve SQLite kullanılarak geliştirilen bir kargo otomasyon sistemidir.

## 📖 Projenin Ortaya Çıkış Hikâyesi

Görsel Programlama dersi kapsamında başlangıçta bir oyun
geliştirmemiz istenmişti. Ancak daha önce geliştirdiğim
bir yazılım fikrini genişletmek amacıyla kişisel inisiyatif
alarak bir kargo otomasyon sistemi geliştirmeyi tercih ettim.

Daha önce KargoGO adında, kargo sektöründe sahada çalışan
personellere yönelik bir mobil uygulama geliştirmiştim.

Bu mobil uygulama, kargo adreslerinin taratılarak sepete
eklenmesini ve sepetteki teslimat adreslerinin optimize
edilerek uygun bir teslimat sırasına dönüştürülmesini sağlıyordu.

Bu projede ise kargo sektörünün saha operasyonlarından
ziyade şube içerisindeki operasyonlarına odaklanmak istedim.

Bir kargo firmasının şubesinde ihtiyaç duyabileceği personel
kayıt, kargo kayıt, kargo takip, durum güncelleme ve raporlama
işlemlerini tek bir masaüstü uygulamasında bir araya
getirmeyi hedefledim.

Böylece KargoGO markası altında birbirini tamamlayan
iki farklı yazılım geliştirmiş oldum:

- **KargoGO Mobil:** Saha operasyonları ve teslimat optimizasyonu.
- **KargoGO Otomasyon:** Şube operasyonları ve kargo yönetimi.

Bu projeyi geliştirirken ders kapsamında öğrendiğim
teknolojileri gerçek hayatta karşılığı olan bir problem
üzerinde uygulamayı amaçladım.

## 🎯 Projenin Amacı

Kargo firmalarının şube içerisindeki operasyonlarını
dijital ortamda yönetebilmelerini sağlamak, manuel işlemleri
azaltmak ve kargo süreçlerinin takibini kolaylaştırmaktır.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme |
| Windows Forms | Kullanıcı arayüzü tasarımı |
| SQLite | Veritabanı yönetimi |
| ADO.NET | Veritabanı işlemleri |
| System.Data.SQLite | SQLite bağlantısı |
| WinForms.DataVisualization | Grafik ve istatistik oluşturma |
| Visual Studio 2026 | Geliştirme ortamı |
| Git ve GitHub | Versiyon kontrolü |

## ✨ Projenin Özellikleri

### Personel İşlemleri

- Yeni personel kaydı oluşturma
- Kullanıcı adı ve şifre ile giriş yapma
- Şifrelerin hash yöntemiyle saklanması
- Oturum açma ve kapatma işlemleri

### Kargo Kayıt İşlemleri

- Gönderici ve alıcı bilgilerinin kaydedilmesi
- Otomatik takip numarası oluşturulması
- Kargo ağırlığına göre otomatik ücret hesaplanması
- Gönderim tarihinin belirlenmesi
- Kargoların veritabanına kaydedilmesi

### Kargo Yönetimi

- Kayıtlı kargoların listelenmesi
- Kargo arama işlemleri
- Kargo durumunun güncellenmesi
- Kargo kayıtlarının silinmesi

### Kargo Takip

- Takip numarası ile kargo sorgulama
- Gönderici ve alıcı bilgilerinin görüntülenmesi
- Güncel kargo durumunun görüntülenmesi
- Kargo ağırlığı ve ücret bilgilerinin görüntülenmesi

### Raporlar ve İstatistikler

- Toplam kargo sayısı
- Toplam kargo ücreti
- Şubede bulunan kargo sayısı
- Yolda bulunan kargo sayısı
- Dağıtımda bulunan kargo sayısı
- Teslim edilen kargo sayısı
- Grafiksel istatistikler
- Raporların TXT dosyası olarak kaydedilmesi

## 🖥️ Uygulama Ekranları

Proje toplam 7 form ekranından oluşmaktadır.

| No | Ekran | Açıklama |
|---|---|---|
| 1 | Personel Giriş | Kullanıcı giriş işlemleri |
| 2 | Personel Kayıt | Yeni personel oluşturma |
| 3 | Ana Menü | Uygulama içi navigasyon |
| 4 | Yeni Kargo Kaydı | Yeni kargo oluşturma |
| 5 | Kargo Yönetimi | Listeleme, arama, güncelleme ve silme |
| 6 | Kargo Takip | Takip numarası ile sorgulama |
| 7 | Raporlar ve İstatistikler | Grafikler ve raporlama |

## 🗄️ Veritabanı Yapısı

Projede SQLite veritabanı kullanılmaktadır.

Veritabanı iki temel tablodan oluşmaktadır:

### Personeller

- PersonelID
- Ad
- Soyad
- KullaniciAdi
- SifreHash

### Kargolar

- KargoID
- TakipNo
- Gonderen
- Alici
- Telefon
- Sehir
- Adres
- Agirlik
- Ucret
- KayitTarihi
- Durum
- PersonelID

Personeller ve Kargolar tabloları arasında yabancı anahtar
(Foreign Key) ilişkisi bulunmaktadır.

Veritabanı, uygulama ilk çalıştırıldığında otomatik olarak
oluşturulmaktadır.

Kişisel verilerin korunması amacıyla mevcut veritabanı
dosyası GitHub deposuna dahil edilmemiştir.

## 📚 Ders Kapsamında Kullanılan Konular

- Windows Forms kontrolleri
- Olay tabanlı programlama
- Formlar arası veri aktarımı
- MenuStrip
- MessageBox ve DialogResult
- ListView
- ComboBox
- NumericUpDown
- DateTimePicker
- Timer
- SQLite veritabanı bağlantısı
- SQL sorguları
- Parametreli SQL komutları
- Chart kontrolü
- SaveFileDialog
- StreamWriter ve dosyalama işlemleri
- Try-Catch ile hata yönetimi

## 🚀 Kurulum ve Çalıştırma

1. GitHub üzerinden projeyi indirin veya klonlayın.
2. KargoGO_otomasyonu.slnx dosyasını Visual Studio ile açın.
3. Gerekli NuGet paketlerini geri yükleyin.
4. F5 tuşuna basarak uygulamayı çalıştırın.
5. Personel kayıt ekranından yeni bir hesap oluşturun.
6. Oluşturduğunuz hesap ile sisteme giriş yapın.

SQLite veritabanı uygulama tarafından otomatik oluşturulacaktır.

## 🔮 Gelecekte Eklenebilecek Özellikler

- KargoGO mobil uygulaması ile entegrasyon
- Barkod ve QR kod desteği
- Şubeler arası kargo yönetimi
- Personel yetkilendirme sistemi
- Teslimat rotalarının optimizasyonu
- PDF ve Excel formatında raporlama
- Müşterilere otomatik bildirim gönderilmesi

## 👨‍💻 Geliştirici

**Enes Güler**

Görsel Programlama Dersi Projesi

2026

---

**KargoGO — Saha operasyonlarından şube yönetimine.**
