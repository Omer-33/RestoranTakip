using RestoranTakip.Core.Models;

namespace RestoranTakip.Core.Interfaces;

public interface IOdenebilir
{
    string YontemAdi { get; }
    string KuralOzeti { get; }
    OdemeSonucu OdemeYap(decimal tutar);
}
