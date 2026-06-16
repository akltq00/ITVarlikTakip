using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using ITVarlikTakip.Infrastructure.Configuration;
using ITVarlikTakip.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ITVarlikTakip.Infrastructure.Services;

public class KimlikService(
    UserManager<UygulamaKullanici> userManager,
    IOptions<JwtAyarlar> jwtOptions) : IKimlikService
{
    private readonly JwtAyarlar _jwt = jwtOptions.Value;

    public async Task<GirisYaniti?> GirisYapAsync(GirisIstegi istek, CancellationToken ct = default)
    {
        var kullanici = await userManager.FindByEmailAsync(istek.Eposta);
        if (kullanici is null) return null;
        if (!await userManager.CheckPasswordAsync(kullanici, istek.Sifre)) return null;

        var roller = (await userManager.GetRolesAsync(kullanici)).ToList();
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, kullanici.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, kullanici.Email ?? string.Empty),
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, kullanici.TamAd)
        };
        claims.AddRange(roller.Select(r => new Claim(ClaimTypes.Role, r)));

        var anahtar = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Anahtar));
        var imzalar = new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256);
        var son = DateTime.UtcNow.AddMinutes(_jwt.SureDakika);
        var token = new JwtSecurityToken(
            issuer: _jwt.Veren,
            audience: _jwt.Audiyans,
            claims: claims,
            expires: son,
            signingCredentials: imzalar);

        var yazici = new JwtSecurityTokenHandler();
        var erisim = yazici.WriteToken(token);
        return new GirisYaniti(erisim, son, kullanici.Email ?? string.Empty, roller);
    }
}
