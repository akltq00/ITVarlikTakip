using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Common.Models;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/varliklar")]
[Authorize]
public class VarliklarController(IVarlikService varlik) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<SayfalamaSonucu<VarlikListeOgesiDto>>> Listele(
        [FromQuery] string? arama,
        [FromQuery] Guid? kategoriId,
        [FromQuery] Guid? durumId,
        [FromQuery] Guid? lokasyonId,
        [FromQuery] Guid? departmanId,
        [FromQuery] Guid? tedarikciId,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 20,
        CancellationToken ct = default)
    {
        var filtre = new VarlikFiltreDto(arama, kategoriId, durumId, lokasyonId, departmanId, tedarikciId);
        var sonuc = await varlik.ListeleAsync(filtre, new SayfalamaIstegi(sayfa, sayfaBoyutu), ct);
        return Ok(sonuc);
    }

    [HttpGet("toplam")]
    public async Task<ActionResult<int>> Toplam(CancellationToken ct) => Ok(await varlik.ToplamSayAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VarlikDetayDto>> Getir(Guid id, CancellationToken ct)
    {
        var v = await varlik.GetirAsync(id, ct);
        return v is null ? NotFound() : Ok(v);
    }

    [HttpPost]
    public async Task<ActionResult<VarlikDetayDto>> Olustur([FromBody] VarlikOlusturDto dto, CancellationToken ct)
    {
        var v = await varlik.OlusturAsync(dto, ct);
        return CreatedAtAction(nameof(Getir), new { id = v.Id }, v);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VarlikDetayDto>> Guncelle(Guid id, [FromBody] VarlikGuncelleDto dto, CancellationToken ct)
    {
        var v = await varlik.GuncelleAsync(id, dto, ct);
        return v is null ? NotFound() : Ok(v);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Sil(Guid id, CancellationToken ct) =>
        await varlik.YumusakSilAsync(id, ct) ? NoContent() : NotFound();
}
