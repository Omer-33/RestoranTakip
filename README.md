# Restoran & Kafe Sipariş Takip Sistemi

C# / .NET 10 Windows Forms ile **Katmanlı Mimari** ve **Nesne Yönelimli Programlama (OOP)** ilkeleri uygulanarak geliştirilmiş restoran ve kafe sipariş yönetim uygulaması.

## Mimari Yapı

Proje, iş mantığı ve kullanıcı arayüzünü birbirinden tamamen ayıran iki katmandan oluşur:

- **`RestoranTakip.Core`**: Tüm soyut modeller (`Urun`, `Siparis`), arayüzler (`IOdenebilir`, `IKampanyalanabilir`, `IRaporlanabilir`), kapsülleme doğrulamaları, ödeme stratejileri, generic koleksiyonlar ve merkezi servis motorunu (`RestoranServisi`) içerir.
- **`RestoranTakip` (`RestoranTakip.UI`)**: Windows Forms arayüz katmanıdır (`Form1`). Hesaplama veya tip ayrımı barındırmadan kullanıcı girdilerini `RestoranServisi`'ne iletir, doğrulama istisnalarını `try-catch` ile yönetir ve sonuçları `DataGridView`, `ComboBox` ve fiş/rapor ekranlarında gösterir.

## Öne Çıkan Özellikler ve OOP Tasarımı

- **Kapsülleme (Encapsulation)**: `Urun`, `Siparis`, `MasaSiparisi`, `PaketSiparisi`, `SiparisKalemi` ve `OdemeSonucu` sınıflarında alanlar `private` tanımlıdır; geçersiz fiyat, adet, masa no (1–100) veya teslimat mesafesi (0–30 km) gibi durumlarda `ArgumentException` fırlatılır. Koleksiyonlar dışarıya `IReadOnlyList` olarak sunulur.
- **Kalıtım ve Soyutlama**:
  - `Urun` soyut sınıfından türeyen `Yiyecek`, `Icecek` ve `Tatli` sınıfları kategori, KDV oranı ve net fiyat hesaplamalarını `override` eder.
  - `Siparis` soyut sınıfından türeyen `MasaSiparisi` (%10 kuver) ve `PaketSiparisi` (500 TL altı siparişlerde mesafeye bağlı kurye ücreti, 500 TL ve üzeri ücretsiz teslimat) servis kurallarını uygular.
- **Çok Biçimlilik (Polymorphism)**:
  - Ödeme yöntemleri (`NakitOdeme`, `KrediKartiOdeme`, `YemekKartiOdeme`) `IOdenebilir` arayüzünü uygular:
    - **Nakit**: %5 peşin indirim
    - **Kredi Kartı**: %2 POS hizmet farkı
    - **Yemek Kartı**: Tek seferde 2.500 TL üst limit denetimi
- **Kampanya Kuponları & Gün Sonu Raporu**: `Dictionary<string, decimal>` ile kupon doğrulama (`OGRENCI10`, `HOSGELDIN15`, `VIP20`), `IRaporlanabilir` ile sipariş fişi üretimi ve tamamlanan siparişler üzerinden ödeme/sipariş tipi bazlı gün sonu ciro raporu.

## Gereksinimler ve Çalıştırma

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (Windows Desktop / WinForms desteği ile)
- Visual Studio 2022 / 2026 veya CLI:

```bash
dotnet restore RestoranTakip.slnx
dotnet build RestoranTakip.slnx
dotnet run --project RestoranTakip/RestoranTakip.UI.csproj
```

## Geliştiriciler

- **Ömer Faruk Paksoy** — WinForms arayüz tasarımı (`Form1`), `DataGridView`/`ComboBox` veri bağlama, `try-catch` hata yönetimi, kullanıcı doğrulamaları ve fiş/rapor ekranları entegrasyonu
- **Ege Özçelik** — `RestoranTakip.Core` OOP sınıf hiyerarşisi, arayüzler (`IOdenebilir`, `IKampanyalanabilir`, `IRaporlanabilir`), ödeme sınıfları ve `RestoranServisi` iş mantığı katmanı
