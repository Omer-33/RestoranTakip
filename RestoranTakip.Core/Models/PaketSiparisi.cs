namespace RestoranTakip.Core.Models;

public class PaketSiparisi : Siparis
{
    private string _teslimatAdresi = string.Empty;
    private decimal _mesafeKm;

    public PaketSiparisi(int siparisNo, string teslimatAdresi, decimal mesafeKm) : base(siparisNo)
    {
        TeslimatAdresi = teslimatAdresi;
        MesafeKm = mesafeKm;
    }

    public string TeslimatAdresi
    {
        get => _teslimatAdresi;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 5)
                throw new ArgumentException("Teslimat adresi en az 5 karakter olmalıdır.");
            _teslimatAdresi = value.Trim();
        }
    }

    public decimal MesafeKm
    {
        get => _mesafeKm;
        set
        {
            if (value <= 0 || value > 30)
                throw new ArgumentException("Teslimat mesafesi 0 ile 30 km arasında olmalıdır.");
            _mesafeKm = Math.Round(value, 1);
        }
    }

    public override string SiparisTipi => "Paket Servis";
    public override string DetayOzeti => $"{TeslimatAdresi} ({MesafeKm:0.0} km)";

    public override decimal ServisUcretiHesapla()
    {
        if (AraToplamHesapla() >= 500m)
            return 0m;

        return Math.Round(30m + (_mesafeKm * 8m), 2);
    }
}