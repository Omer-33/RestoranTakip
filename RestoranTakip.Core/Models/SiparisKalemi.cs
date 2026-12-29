namespace RestoranTakip.Core.Models;

public class SiparisKalemi
{
    private readonly Urun _urun;
    private int _adet;

    public SiparisKalemi(Urun urun, int adet)
    {
        _urun = urun ?? throw new ArgumentNullException(nameof(urun), "Ürün boş olamaz.");
        Adet = adet;
    }

    public Urun Urun => _urun;
    public string UrunKodu => _urun.Kod;
    public string UrunAdi => _urun.Ad;
    public string Kategori => _urun.Kategori;
    public decimal BirimNetFiyat => _urun.NetFiyatHesapla();

    public int Adet
    {
        get => _adet;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Ürün adedi en az 1 olmalıdır.");
            _adet = value;
        }
    }

    public decimal SatirToplami => Math.Round(BirimNetFiyat * _adet, 2);
}