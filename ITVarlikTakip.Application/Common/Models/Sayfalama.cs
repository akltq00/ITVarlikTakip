namespace ITVarlikTakip.Application.Common.Models;

public record SayfalamaSonucu<T>(IReadOnlyList<T> Oge, int Toplam, int Sayfa, int SayfaBoyutu);

public record SayfalamaIstegi(int Sayfa = 1, int SayfaBoyutu = 20)
{
    public int GecerliSayfa => Sayfa < 1 ? 1 : Sayfa;
    public int GecerliSayfaBoyutu => SayfaBoyutu is < 1 or > 200 ? 20 : SayfaBoyutu;
}
