# Apartman / Site Yönetim Sistemi

Modern apartman ve site yaşamında oluşan yönetimsel süreçleri dijital ortama taşımak amacıyla geliştirilmiş web tabanlı bir yönetim sistemidir. Proje; blok, daire, sakin, aidat, arıza, duyuru, gider, abonelik ve reklam yönetimi gibi temel ihtiyaçları tek panel üzerinden yönetmeyi hedefler.

## Projenin Amacı

Bu projenin amacı, apartman veya site yönetiminde yapılan işlemleri daha düzenli, hızlı ve takip edilebilir hale getirmektir. Yönetim tarafında veri girişini ve kontrolü kolaylaştırırken, sistemin genel yapısını modüler ve geliştirilebilir şekilde kurmak hedeflenmiştir.

## Öne Çıkan Özellikler

- Blok yönetimi
- Daire yönetimi
- Sakin yönetimi
- Aidat takibi ve ödeme durumu kontrolü
- Arıza kayıt yönetimi
- Duyuru paylaşımı
- Gider takibi
- Daire bazlı abonelik bilgileri yönetimi
- Reklam yönetimi ve görsel yükleme
- Admin paneli ile yönetim alanının ayrılması
- Dashboard üzerinde özet istatistiklerin gösterilmesi
- Filtreleme, arama ve listeleme işlemleri

## Kullanılan Teknolojiler

- **C#**
- **ASP.NET Core MVC**
- **.NET 8**
- **Entity Framework Core**
- **SQL Server**
- **Razor View Engine**
- **HTML / CSS / Bootstrap**
- **JavaScript**
- **LINQ**
- **Data Annotations**

## Proje Mimarisi

Proje, **ASP.NET Core MVC** mimarisi ile geliştirilmiştir.

- **Models**: Veritabanı tablolarını ve iş nesnelerini içerir.
- **Views**: Kullanıcı arayüzü sayfalarını içerir.
- **Controllers**: Kullanıcı işlemlerini yönetir ve iş akışını kontrol eder.
- **Data**: `SiteDbContext` sınıfı ile veritabanı bağlantısını ve ilişkileri yönetir.
- **Migrations**: Veritabanı şema değişikliklerini içerir.
- **wwwroot**: Statik dosyalar, görseller, CSS ve JavaScript dosyalarını barındırır.

## Modüller

### 1. Blok Yönetimi
Blok ekleme, güncelleme, silme ve listeleme işlemleri yapılabilir.

### 2. Daire Yönetimi
Daireler bloklara bağlı olarak oluşturulur. Kat, daire numarası, metrekare ve aktiflik bilgileri tutulur.

### 3. Sakin Yönetimi
Sakinlerin ad soyad, telefon, e-posta, giriş tarihi ve bağlı oldukları daire bilgileri yönetilir. Ayrıca sakin detay ekranında aidat geçmişi ve abonelik bilgileri görüntülenebilir.

### 4. Aidat Yönetimi
Daire bazlı aidat tanımlanabilir. Aidat ayı, tutar, ödeme tarihi ve ödendi bilgisi tutulur.

### 5. Arıza Yönetimi
Dairelerden gelen arıza kayıtları açıklama, kayıt tarihi, çözüm tarihi ve durum bilgileri ile takip edilir.

### 6. Duyuru Yönetimi
Yönetim tarafından oluşturulan duyurular başlık, içerik, tarih ve önem derecesi ile sisteme eklenebilir.

### 7. Gider Yönetimi
Apartman veya siteye ait giderler tür, tutar, tarih ve açıklama bilgileri ile kaydedilir.

### 8. Abonelik Yönetimi
Elektrik, su, doğalgaz gibi daireye özel abonelik bilgileri saklanır.

### 9. Reklam Yönetimi
Sisteme reklam eklenebilir, düzenlenebilir ve silinebilir. Reklam görselleri yüklenebilir ve sağ/sol konumlara göre gösterilebilir.

### 10. Admin Paneli
Yönetimsel işlemler için ayrı bir panel yapısı bulunmaktadır. Böylece normal kullanıcı deneyimi ile yönetici işlemleri birbirinden ayrılmıştır.

## Veritabanı Modelleri

Projede kullanılan temel tablolar/model sınıfları:

- `Blok`
- `Daire`
- `Sakin`
- `Aidat`
- `ArizaKaydi`
- `Duyuru`
- `Gider`
- `Abonelik`
- `Reklam`
- `Paylasim`

## Veri İlişkileri

Projede ilişkisel veritabanı yapısı kullanılmıştır.

- Bir **Blok**, birden fazla **Daire** içerebilir.
- Bir **Daire**, birden fazla **Sakin** içerebilir.
- Bir **Daire**, birden fazla **Aidat** kaydı içerebilir.
- Bir **Daire**, birden fazla **Arıza Kaydı** içerebilir.
- Bir **Daire**, birden fazla **Abonelik** kaydı içerebilir.

Bu ilişkiler `Entity Framework Core` üzerinden `SiteDbContext` içinde tanımlanmıştır.

## Kurulum Adımları

### Gereksinimler

Projeyi çalıştırmak için aşağıdaki araçların yüklü olması gerekir:

- .NET 8 SDK
- SQL Server
- Visual Studio 2022 veya üzeri

### 1. Projeyi klonlayın veya indirin

```bash
git clone <repo-link>
