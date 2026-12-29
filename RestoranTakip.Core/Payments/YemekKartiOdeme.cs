using RestoranTakip.Core.Interfaces;
using RestoranTakip.Core.Models;

namespace RestoranTakip.Core.Payments;

public class YemekKartiOdeme : IOdenebilir
{
    private readonly decimal _tekSeferLimit;

    public YemekKartiOdeme(decimal tekSeferLimit = 2500m)
    {
        if (tekSeferLimit <= 0)
            throw new ArgumentException("Yemek kartı limiti pozitif olmalıdır.");
        _tekSeferLimit = tekSeferLimit;
    }

    public string YontemAdi => "Yemek Kartı";
    public string KuralOzeti => $"Komisyonsuz ödeme. Tek seferde üst limit: {_tekSeferLimit:N0} TL.";

    public OdemeSonucu OdemeYap(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Ödenecek tutar 0'dan büyük olmalıdır.");

        if (tutar > _tekSeferLimit)
            throw new InvalidOperationException(
                $"Yemek kartı tek seferlik işlem limitini ({_tekSeferLimit:N2} TL) aştınız. Lütfen başka bir ödeme yöntemi seçin.");

        return new OdemeSonucu(
            YontemAdi,
            tutar,
            Math.Round(tutar, 2),
            $"Yemek kartı ile komisyonsuz tahsil edildi (Limit: {_tekSeferLimit:N0} TL).");
    }

    public override string ToString() => YontemAdi;
}