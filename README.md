# GuzellikSalonuProjesi
Güzellik Salonu Randevu ve Yönetim Sistemi

## Windows Forms Uygulaması

Visual Studio uygulaması `GuzellikSalonuOtomasyonu/` klasöründe yer alır. Çözüm dosyası: `GuzellikSalonuOtomasyonu.slnx`.

### Gereksinimler

- Visual Studio 2026 (**.NET masaüstü geliştirme** iş yükü ile) veya .NET 10 SDK
- SQL Server Express (`.\SQLEXPRESS` örneği) ve Windows kimlik doğrulaması

### Çalıştırma

1. `GuzellikSalonuOtomasyonu.slnx` dosyasını Visual Studio ile açın.
2. Yapılandırmanın **Debug** olduğundan emin olun.
3. **F5** tuşuna veya yeşil **Başlat (▶)** düğmesine basın.

Komut satırından çalıştırmak için:

```bash
dotnet restore
dotnet run --project GuzellikSalonuOtomasyonu/GuzellikSalonuOtomasyonu.csproj
```

### Ekranlar

| Form | Görevi |
|---|---|
| `Form1` | Müşteri Kayıt ana ekranı ve diğer ekranlara geçiş |
| `FrmMusteriListesi` | Müşteri listeleme, arama, güncelleme ve silme |
| `FrmRandevu` | Randevu ekleme, listeleme, güncelleme ve silme |
| `FrmRapor` | Raporlar |
| `FrmKayitlar` | Personel, hizmet, randevu, ödeme ve izin kayıtlarını listeleme |

Veritabanı bağlantısı `.\SQLEXPRESS` üzerinde Windows kimlik doğrulaması ile yapılır. SQL betikleri depodaki `02_Stored_Procedures`, `03_Triggerlar_ve_Indexler` klasörlerinde ve kök dizindeki tablo dosyalarında bulunur.
