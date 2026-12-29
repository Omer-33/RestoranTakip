using RestoranTakip.Core.Interfaces;
using RestoranTakip.Core.Models;

namespace RestoranTakip.Core.Payments;

public class KrediKartiOdeme : IOdenebilir
{
    private readonly decimal _komisyonOrani;

    public KrediKartiOdeme(decimal komisyonOrani = 0.02m)
    {
        if (komisyonOrani < 0m || komisyonOrani > 0.20m)
            throw new ArgumentException("Komisyon oranı %0 ile %20 arasında olmalıdır.");
        _komisyonOrani = komisyonOrani;
    }

    public string YontemAdi => "Kredi Kartı";
    public string KuralOzeti => $"Kredi kartı ile ödemede %{_komisyonOrani * 100:0.##} POS hizmet farkı uygulanır.";

    public OdemeSonucu OdemeYap(decimal tutar)
    {
        if (tutar <= 0)
            throw new ArgumentException("Ödenecek tutar 0'dan büyük olmalıdır.");

        decimal komisyon = Math.Round(tutar * _komisyonOrani, 2);
        decimal netTutar = Math.Round(tutar + komisyon, 2);

        return new OdemeSonucu(
            YontemAdi,
            tutar,
            netTutar,
            $"%{_komisyonOrani * 100:0.##} POS hizmet farkı eklendi (+{komisyon:N2} TL).");
    }

    public override string ToString() => YontemAdi;
}