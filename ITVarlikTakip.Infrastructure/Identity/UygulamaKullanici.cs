using Microsoft.AspNetCore.Identity;

namespace ITVarlikTakip.Infrastructure.Identity;

public class UygulamaKullanici : IdentityUser<Guid>
{
    public string TamAd { get; set; } = string.Empty;
}
