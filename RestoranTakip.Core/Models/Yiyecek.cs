namespace RestoranTakip.Core.Models;

public class Yiyecek : Urun
{
    private bool _sicakServis;
    private int _hazirlamaSuresiDk;

    public Yiyecek(string kod, string ad, decimal bazFiyat, bool sicakServis = true, int hazirlamaSuresiDk = 15)
        : base(kod, ad, bazFiyat)
    {
        SicakServis = sicakServis;
        HazirlamaSuresiDk = hazirlamaSuresiDk;
    }

    public bool SicakServis
    {
        get => _sicakServis;
        set => _sicakServis = value;
    }

    public int HazirlamaSuresiDk
    {
        get => _hazirlamaSuresiDk;
        set
        {
            if (value <= 0 || value > 180)
                throw new ArgumentException("Hazırlama süresi 1 ile 180 dakika arasında olmalıdır.");
            _hazirlamaSuresiDk = value;
        }
    }

    public override string Kategori => "Yiyecek";
    public override decimal VergiOrani => 0.10m;

    public override decimal NetFiyatHesapla()
    {
        decimal kdvliFiyat = BazFiyat * (1m + VergiOrani);
        decimal servisFarki = SicakServis ? 15m : 0m;
        return Math.Round(kdvliFiyat + servisFarki, 2);
    }

    public override string RaporOlustur()
    {
        string servis = SicakServis ? "Sıcak Servis (+15 TL)" : "Soğuk Servis";
        return $"{base.RaporOlustur()} | {servis}, ~{HazirlamaSuresiDk} dk";
    }
}