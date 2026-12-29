namespace RestoranTakip.Core.Models;

public enum IcecekBoyutu
{
    Kucuk,
    Orta,
    Buyuk
}

public class Icecek : Urun
{
    private IcecekBoyutu _boyut;
    private bool _sogukMu;

    public Icecek(string kod, string ad, decimal bazFiyat, IcecekBoyutu boyut = IcecekBoyutu.Orta, bool sogukMu = true)
        : base(kod, ad, bazFiyat)
    {
        Boyut = boyut;
        SogukMu = sogukMu;
    }

    public IcecekBoyutu Boyut
    {
        get => _boyut;
        set => _boyut = value;
    }

    public bool SogukMu
    {
        get => _sogukMu;
        set => _sogukMu = value;
    }

    public override string Kategori => "İçecek";
    public override decimal VergiOrani => 0.10m;

    public override decimal NetFiyatHesapla()
    {
        decimal boyutCarpani = Boyut switch
        {
            IcecekBoyutu.Kucuk => 1.00m,
            IcecekBoyutu.Orta => 1.25m,
            IcecekBoyutu.Buyuk => 1.50m,
            _ => 1.00m
        };

        return Math.Round(BazFiyat * boyutCarpani * (1m + VergiOrani), 2);
    }

    public override string RaporOlustur()
    {
        string sicaklik = SogukMu ? "Soğuk" : "Sıcak";
        return $"{base.RaporOlustur()} | Boyut: {Boyut}, {sicaklik}";
    }
}