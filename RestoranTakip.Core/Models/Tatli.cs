namespace RestoranTakip.Core.Models;

public class Tatli : Urun
{
    private bool _ekstraSos;
    private bool _glutensizMi;

    public Tatli(string kod, string ad, decimal bazFiyat, bool ekstraSos = false, bool glutensizMi = false)
        : base(kod, ad, bazFiyat)
    {
        EkstraSos = ekstraSos;
        GlutensizMi = glutensizMi;
    }

    public bool EkstraSos
    {
        get => _ekstraSos;
        set => _ekstraSos = value;
    }

    public bool GlutensizMi
    {
        get => _glutensizMi;
        set => _glutensizMi = value;
    }

    public override string Kategori => "Tatlı";
    public override decimal VergiOrani => 0.20m;

    public override decimal NetFiyatHesapla()
    {
        decimal ekUcret = (EkstraSos ? 25m : 0m) + (GlutensizMi ? 20m : 0m);
        return Math.Round((BazFiyat + ekUcret) * (1m + VergiOrani), 2);
    }

    public override string RaporOlustur()
    {
        string ozellik = $"{(EkstraSos ? "Ekstra Soslu" : "Sade")}, {(GlutensizMi ? "Glutensiz" : "Standart")}";
        return $"{base.RaporOlustur()} | {ozellik}";
    }
}