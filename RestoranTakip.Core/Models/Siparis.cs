using System.Text;
using RestoranTakip.Core.Interfaces;

namespace RestoranTakip.Core.Models;

public abstract class Siparis : IKampanyalanabilir, IRaporlanabilir
{
    private readonly int _siparisNo;
    private readonly List<SiparisKalemi> _kalemler = new();
    private readonly DateTime _olusturmaTarihi;
    private decimal _indirimOrani;
    private string _kuponKodu = string.Empty;
    private OdemeSonucu? _odemeSonucu;

    protected Siparis(int siparisNo)
    {
        if (siparisNo <= 0)
            throw new ArgumentException("Sipariş numarası pozitif olmalıdır.");

        _siparisNo = siparisNo;
        _olusturmaTarihi = DateTime.Now;
    }

    public int SiparisNo => _siparisNo;
    public DateTime OlusturmaTarihi => _olusturmaTarihi;
    public IReadOnlyList<SiparisKalemi> Kalemler => _kalemler.AsReadOnly();
    public decimal IndirimOrani => _indirimOrani;
    public string KuponKodu => _kuponKodu;
    public OdemeSonucu? OdemeSonucu => _odemeSonucu;
    public bool TamamlandiMi => _odemeSonucu != null;

    public abstract string SiparisTipi { get; }
    public abstract string DetayOzeti { get; }
    public abstract decimal ServisUcretiHesapla();

    public void UrunEkle(Urun urun, int adet)
    {
        if (TamamlandiMi)
            throw new InvalidOperationException("Ödemesi tamamlanmış siparişe yeni ürün eklenemez.");
        if (urun == null)
            throw new ArgumentNullException(nameof(urun));
        if (adet <= 0)
            throw new ArgumentException("Eklenecek adet 0'dan büyük olmalıdır.");

        var mevcut = _kalemler.FirstOrDefault(k => k.UrunKodu == urun.Kod);
        if (mevcut != null)
            mevcut.Adet += adet;
        else
            _kalemler.Add(new SiparisKalemi(urun, adet));
    }

    public bool UrunCikar(string urunKodu)
    {
        if (TamamlandiMi)
            throw new InvalidOperationException("Ödemesi tamamlanmış siparişten ürün çıkarılamaz.");

        var kalem = _kalemler.FirstOrDefault(k => k.UrunKodu.Equals(urunKodu, StringComparison.OrdinalIgnoreCase));
        if (kalem == null) return false;
        return _kalemler.Remove(kalem);
    }

    public decimal AraToplamHesapla()
    {
        return Math.Round(_kalemler.Sum(k => k.SatirToplami), 2);
    }

    public decimal IndirimTutariHesapla()
    {
        return Math.Round(AraToplamHesapla() * _indirimOrani, 2);
    }

    public decimal GenelToplamHesapla()
    {
        if (_kalemler.Count == 0) return 0m;
        decimal toplam = AraToplamHesapla() - IndirimTutariHesapla() + ServisUcretiHesapla();
        return Math.Round(Math.Max(toplam, 0m), 2);
    }

    public decimal IndirimUygula(decimal oran)
    {
        if (TamamlandiMi)
            throw new InvalidOperationException("Tamamlanmış siparişe indirim uygulanamaz.");
        if (oran < 0m || oran > 0.50m)
            throw new ArgumentException("İndirim oranı %0 ile %50 arasında olmalıdır.");

        _indirimOrani = oran;
        return IndirimTutariHesapla();
    }

    public void KuponUygula(string kuponKodu, decimal oran)
    {
        IndirimUygula(oran);
        _kuponKodu = kuponKodu.Trim().ToUpperInvariant();
    }

    public OdemeSonucu OdemeAl(IOdenebilir odemeYontemi)
    {
        if (TamamlandiMi)
            throw new InvalidOperationException("Bu siparişin ödemesi zaten tamamlanmıştır.");
        if (odemeYontemi == null)
            throw new ArgumentNullException(nameof(odemeYontemi), "Ödeme yöntemi seçilmelidir.");
        if (_kalemler.Count == 0)
            throw new InvalidOperationException("Boş sipariş için ödeme alınamaz.");

        decimal odenecekTutar = GenelToplamHesapla();
        _odemeSonucu = odemeYontemi.OdemeYap(odenecekTutar);
        return _odemeSonucu;
    }

    public virtual string RaporOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"================ SİPARİŞ FİŞİ #{SiparisNo} ================");
        sb.AppendLine($"Tarih       : {OlusturmaTarihi:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Sipariş Tipi: {SiparisTipi} ({DetayOzeti})");
        sb.AppendLine("--------------------------------------------------------");

        foreach (var kalem in _kalemler)
        {
            sb.AppendLine($"{kalem.UrunAdi,-22} x{kalem.Adet,-3}  {kalem.SatirToplami,10:N2} TL");
        }

        sb.AppendLine("--------------------------------------------------------");
        sb.AppendLine($"Ara Toplam    : {AraToplamHesapla(),10:N2} TL");
        if (_indirimOrani > 0)
        {
            string kuponMetni = string.IsNullOrEmpty(_kuponKodu) ? "" : $" ({_kuponKodu})";
            sb.AppendLine($"İndirim (%{_indirimOrani * 100:0}){kuponMetni}: -{IndirimTutariHesapla(),9:N2} TL");
        }
        sb.AppendLine($"Servis/Kurye  : {ServisUcretiHesapla(),10:N2} TL");
        sb.AppendLine($"GENEL TOPLAM  : {GenelToplamHesapla(),10:N2} TL");

        if (_odemeSonucu != null)
        {
            sb.AppendLine("--------------------------------------------------------");
            sb.AppendLine(_odemeSonucu.RaporOlustur());
        }

        sb.AppendLine("========================================================");
        return sb.ToString();
    }
}