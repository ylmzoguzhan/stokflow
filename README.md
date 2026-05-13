# StokFlow

StokFlow, ürün, satış, satın alım ve stok hareketlerini takip etmek için hazırlanmış ASP.NET Core MVC uygulamasıdır. Proje DB First yaklaşımıyla, verilen SQL Server veritabanı üzerinden scaffold edilen modellerle geliştirilmiştir.

## Neler Var?

- Ürün ekleme, güncelleme ve görsel yükleme
- Kategori ve müşteri eklemek için Yardımcı Menü
- Satış oluşturma, iskonto hesaplama ve stok düşme
- Satın alım oluşturma ve stok artırma
- Kategori bazlı tarih filtreli satış raporu
- Ürün bazlı stok raporu
- Özet dashboard

## Kullanılanlar

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- DevExtreme DataGrid
- Bootstrap

## Çalıştırma

Önce verilen `db.sql` dosyasını SQL Server üzerinde çalıştırıp `test` veritabanını oluşturun.

Sonra proje klasöründe connection string'i User Secrets ile tanımlayın:

```bash
cd StokFlow
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=test;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True"
```

Uygulamayı çalıştırın:

```bash
dotnet restore
dotnet run
```

Terminalde görünen localhost adresinden uygulamaya erişebilirsiniz.

## Kısa Notlar

- Connection string repo içinde tutulmaz; local ortamda User Secrets üzerinden okunur.
- Satış ve satın alımda tutar, iskonto ve stok hareketleri server tarafında hesaplanır.
- Beklenen iş kuralı hataları için basit bir `ServiceResult` yapısı kullanılmıştır.
- İş mantığı controller yerine service katmanında tutulmuştur.
