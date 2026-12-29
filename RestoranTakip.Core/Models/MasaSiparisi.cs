namespace RestoranTakip.Core.Models;

public class MasaSiparisi : Siparis
{
    private int _masaNo;

    public MasaSiparisi(int siparisNo, int masaNo) : base(siparisNo)
    {
        MasaNo = masaNo;
    }

    public int MasaNo
    {
        get => _masaNo;
        set
        {
            if (value <= 0 || value > 100)
                throw new ArgumentException("Masa numarası 1 ile 100 arasında olmalıdır.");
            _masaNo = value;
        }
    }

    public override string SiparisTipi => "Masa Servisi";
    public override string DetayOzeti => $"Masa #{MasaNo}";

    public override decimal ServisUcretiHesapla()
    {
        return Math.Round(AraToplamHesapla() * 0.10m, 2);
    }
}