using RestoranTakip.Core.Interfaces;

namespace RestoranTakip.Core.Models;

public abstract class Urun : IRaporlanabilir
{
    private string _kod = string.Empty;
    private string _ad = string.Empty;
    private decimal _bazFiyat;

    protected Urun(string kod, string ad, decimal bazFiyat)
    {
        Kod = kod;
        Ad = ad;
        BazFiyat = bazFiyat;
    }

    public string Kod
    {
        get => _kod;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ürün kodu boş olamaz.");
            _kod = value.Trim().ToUpperInvariant();
        }
    }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ürün adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public decimal BazFiyat
    {
        get => _bazFiyat;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Ürün baz fiyatı 0'dan büyük olmalıdır.");
            _bazFiyat = Math.Round(value, 2);
        }
    }

    public abstract string Kategori { get; }
    public abstract decimal VergiOrani { get; }
    public abstract decimal NetFiyatHesapla();

    public virtual string RaporOlustur()
    {
        return $"[{Kod}] {Ad} ({Kategori}) - Baz: {BazFiyat:N2} TL | KDV: %{VergiOrani * 100:0} | Net: {NetFiyatHesapla():N2} TL";
    }

    public override string ToString()
    {
        return $"{Kod} - {Ad} ({NetFiyatHesapla():N2} TL)";
    }
}