using RestoranTakip.Core.Interfaces;

namespace RestoranTakip.Core.Models;

public class OdemeSonucu : IRaporlanabilir
{
    private string _yontemAdi = string.Empty;
    private decimal _brutTutar;
    private decimal _netOdenenTutar;
    private string _aciklama = string.Empty;
    private DateTime _islemTarihi;

    public OdemeSonucu(string yontemAdi, decimal brutTutar, decimal netOdenenTutar, string aciklama)
    {
        YontemAdi = yontemAdi;
        BrutTutar = brutTutar;
        NetOdenenTutar = netOdenenTutar;
        Aciklama = aciklama;
        _islemTarihi = DateTime.Now;
    }

    public string YontemAdi
    {
        get => _yontemAdi;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ödeme yöntemi adı boş olamaz.");
            _yontemAdi = value.Trim();
        }
    }

    public decimal BrutTutar
    {
        get => _brutTutar;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Brüt tutar 0'dan büyük olmalıdır.");
            _brutTutar = Math.Round(value, 2);
        }
    }

    public decimal NetOdenenTutar
    {
        get => _netOdenenTutar;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Net ödenen tutar 0'dan büyük olmalıdır.");
            _netOdenenTutar = Math.Round(value, 2);
        }
    }

    public string Aciklama
    {
        get => _aciklama;
        private set => _aciklama = value?.Trim() ?? string.Empty;
    }

    public DateTime IslemTarihi => _islemTarihi;

    public string RaporOlustur()
    {
        return $"Ödeme Yöntemi : {YontemAdi}\r\n" +
               $"İşlem Tarihi  : {IslemTarihi:dd.MM.yyyy HH:mm}\r\n" +
               $"Sipariş Tutarı: {BrutTutar:N2} TL\r\n" +
               $"Tahsil Edilen : {NetOdenenTutar:N2} TL\r\n" +
               $"Not           : {Aciklama}";
    }
}

