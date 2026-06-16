namespace ITVarlikTakip.Infrastructure.Configuration;

public class JwtAyarlar
{
    public string Anahtar { get; set; } = string.Empty;
    public string Veren { get; set; } = "ITVarlikTakip";
    public string Audiyans { get; set; } = "ITVarlikTakipKullanicilari";
    public int SureDakika { get; set; } = 1440;
}
