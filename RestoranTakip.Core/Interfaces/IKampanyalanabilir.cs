namespace RestoranTakip.Core.Interfaces;

public interface IKampanyalanabilir
{
    decimal IndirimOrani { get; }
    decimal IndirimUygula(decimal oran);
}
