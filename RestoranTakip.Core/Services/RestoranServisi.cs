using System.Text;
using RestoranTakip.Core.Interfaces;
using RestoranTakip.Core.Models;
using RestoranTakip.Core.Payments;

namespace RestoranTakip.Core.Services;

public class RestoranServisi
{
    private readonly List<Urun> _menu = new();
    private readonly Dictionary<string, Urun> _urunIndeksi = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, decimal> _kuponlar = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<IOdenebilir> _odemeYontemleri = new();
    private readonly List<Siparis> _tamamlananSiparisler = new();

    private Siparis? _aktifSiparis;
    private int _sonrakiSiparisNo = 1001;

    public RestoranServisi()
    {
        VarsayilanVerileriYukle();
    }

    public IReadOnlyList<Urun> Menu => _menu.AsReadOnly();
    public IReadOnlyList<IOdenebilir> OdemeYontemleri => _odemeYontemleri.AsReadOnly();
    public IReadOnlyList<Siparis> TamamlananSiparisler => _tamamlananSiparisler.AsReadOnly();
    public IReadOnlyDictionary<string, decimal> Kuponlar => _kuponlar;
    public Siparis? AktifSiparis => _aktifSiparis;

    private void VarsayilanVerileriYukle()
    {
        // Menü ürünleri (List<Urun> içine 3 farklı alt sınıf - Polimorfizm)
        MenuEkle(new Yiyecek("Y01", "Izgara Köfte", 240m, sicakServis: true, hazirlamaSuresiDk: 20));
        MenuEkle(new Yiyecek("Y02", "Tavuklu Sezar Salata", 195m, sicakServis: false, hazirlamaSuresiDk: 10));
        MenuEkle(new Yiyecek("Y03", "Klasik Cheeseburger", 260m, sicakServis: true, hazirlamaSuresiDk: 15));

        MenuEkle(new Icecek("I01", "Filtre Kahve", 70m, IcecekBoyutu.Orta, sogukMu: false));
        MenuEkle(new Icecek("I02", "Buzlu Latte", 85m, IcecekBoyutu.Buyuk, sogukMu: true));
        MenuEkle(new Icecek("I03", "Taze Limonata", 65m, IcecekBoyutu.Kucuk, sogukMu: true));

        MenuEkle(new Tatli("T01", "San Sebastian Cheesecake", 150m, ekstraSos: true, glutensizMi: false));
        MenuEkle(new Tatli("T02", "Fıstıklı Baklava", 170m, ekstraSos: false, glutensizMi: false));
        MenuEkle(new Tatli("T03", "Glutensiz Brownie", 145m, ekstraSos: true, glutensizMi: true));

        // Kampanya Kuponları (Dictionary<string, decimal>)
        _kuponlar["OGRENCI10"] = 0.10m;
        _kuponlar["HOSGELDIN15"] = 0.15m;
        _kuponlar["VIP20"] = 0.20m;

        // Polimorfik Ödeme Yöntemleri (List<IOdenebilir>)
        _odemeYontemleri.Add(new NakitOdeme());
        _odemeYontemleri.Add(new KrediKartiOdeme());
        _odemeYontemleri.Add(new YemekKartiOdeme());
    }

    public void MenuEkle(Urun urun)
    {
        if (urun == null)
            throw new ArgumentNullException(nameof(urun));

        if (_urunIndeksi.ContainsKey(urun.Kod))
            throw new InvalidOperationException($"'{urun.Kod}' kodlu ürün menüde zaten kayıtlı.");

        _menu.Add(urun);
        _urunIndeksi[urun.Kod] = urun;
    }

    public Urun? KodlaUrunBul(string kod)
    {
        if (string.IsNullOrWhiteSpace(kod)) return null;
        return _urunIndeksi.TryGetValue(kod.Trim(), out var urun) ? urun : null;
    }

    public Siparis MasaSiparisiBaslat(int masaNo)
    {
        _aktifSiparis = new MasaSiparisi(_sonrakiSiparisNo++, masaNo);
        return _aktifSiparis;
    }

    public Siparis PaketSiparisiBaslat(string adres, decimal mesafeKm)
    {
        _aktifSiparis = new PaketSiparisi(_sonrakiSiparisNo++, adres, mesafeKm);
        return _aktifSiparis;
    }

    public void AktifSipariseUrunEkle(Urun urun, int adet)
    {
        AktifSiparisiDogrula().UrunEkle(urun, adet);
    }

    public bool AktifSiparistenUrunCikar(string urunKodu)
    {
        return AktifSiparisiDogrula().UrunCikar(urunKodu);
    }

    public decimal AktifSipariseKuponUygula(string kuponKodu)
    {
        var siparis = AktifSiparisiDogrula();

        if (string.IsNullOrWhiteSpace(kuponKodu))
            throw new ArgumentException("Lütfen bir kupon kodu girin.");

        string temizKod = kuponKodu.Trim().ToUpperInvariant();
        if (!_kuponlar.TryGetValue(temizKod, out decimal oran))
            throw new KeyNotFoundException($"'{temizKod}' geçerli bir kupon kodu değil. (Örn: OGRENCI10, HOSGELDIN15, VIP20)");

        siparis.KuponUygula(temizKod, oran);
        return siparis.IndirimTutariHesapla();
    }

    public string AktifSiparisiTamamla(IOdenebilir odemeYontemi)
    {
        var siparis = AktifSiparisiDogrula();
        siparis.OdemeAl(odemeYontemi);

        string fisRaporu = siparis.RaporOlustur();
        _tamamlananSiparisler.Add(siparis);
        _aktifSiparis = null;

        return fisRaporu;
    }

    public void AktifSiparisiIptalEt()
    {
        _aktifSiparis = null;
    }

    public string GunSonuRaporuOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine("============== GÜN SONU ÖZET RAPORU ==============");
        sb.AppendLine($"Tarih                  : {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Tamamlanan Sipariş     : {_tamamlananSiparisler.Count}");

        decimal toplamCiro = _tamamlananSiparisler.Sum(s => s.OdemeSonucu?.NetOdenenTutar ?? 0m);
        sb.AppendLine($"Toplam Tahsilat (Ciro) : {toplamCiro:N2} TL");
        sb.AppendLine("--------------------------------------------------");

        if (_tamamlananSiparisler.Count == 0)
        {
            sb.AppendLine("Henüz tamamlanmış sipariş bulunmamaktadır.");
        }
        else
        {
            sb.AppendLine("Ödeme Yöntemi Dağılımı:");
            foreach (var grup in _tamamlananSiparisler
                .Where(s => s.OdemeSonucu != null)
                .GroupBy(s => s.OdemeSonucu!.YontemAdi))
            {
                decimal tutar = grup.Sum(s => s.OdemeSonucu!.NetOdenenTutar);
                sb.AppendLine($"  - {grup.Key,-15}: {grup.Count()} adet | {tutar:N2} TL");
            }

            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine("Sipariş Tipi Dağılımı:");
            foreach (var grup in _tamamlananSiparisler.GroupBy(s => s.SiparisTipi))
            {
                decimal tutar = grup.Sum(s => s.OdemeSonucu?.NetOdenenTutar ?? 0m);
                sb.AppendLine($"  - {grup.Key,-15}: {grup.Count()} adet | {tutar:N2} TL");
            }
        }

        sb.AppendLine("==================================================");
        return sb.ToString();
    }

    private Siparis AktifSiparisiDogrula()
    {
        return _aktifSiparis ?? throw new InvalidOperationException(
            "Önce bir Masa veya Paket siparişi başlatmalısınız.");
    }
}