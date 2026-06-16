namespace ITVarlikTakip.Application.Dtos;

public record GirisIstegi(string Eposta, string Sifre);
public record GirisYaniti(string ErisimJetonu, DateTime SonKullanma, string Eposta, IReadOnlyList<string> Roller);
