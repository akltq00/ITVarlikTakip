using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class KimlikController(IKimlikService kimlik) : ControllerBase
{
    [HttpPost("giris")]
    [ProducesResponseType(typeof(GirisYaniti), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GirisYaniti>> Giris([FromBody] GirisIstegi istek, CancellationToken ct)
    {
        var sonuc = await kimlik.GirisYapAsync(istek, ct);
        return sonuc is null ? Unauthorized() : Ok(sonuc);
    }
}
