using RestoranTakip.Core.Interfaces;
using RestoranTakip.Core.Models;

namespace RestoranTakip.Core.Payments;

public class NakitOdeme : IOdenebilir
{
    private const decimal NakitIndirimOrani = 0.05m;

    public string YontemAdi => "Nakit";
    public string KuralOzeti => "Nakit ödemede %5 peşin indirimi uygulanır.";

    public OdemeSonucu OdemeYap(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Ödenecek tutar 0'dan büyük olmalıdır.");

        decimal indirim = Math.Round(tutar * NakitIndirimOrani, 2);
        decimal netTutar = Math.Round(tutar - indirim, 2);

        return new OdemeSonucu(
            YontemAdi,
            tutar,
            netTutar,
            $"%5 nakit indirimi uygulandı (-{indirim:N2} TL).");
    }

    public override string ToString() => YontemAdi;
}