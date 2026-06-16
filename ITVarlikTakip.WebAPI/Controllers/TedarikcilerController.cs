using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/tedarikciler")]
[Authorize]
public class TedarikcilerController(ITedarikciService svc) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<TedarikciDto>>> Tumunu(CancellationToken ct) => Ok(await svc.TumunuGetirAsync(ct));
    [HttpGet("{id:guid}")] public async Task<ActionResult<TedarikciDto>> Getir(Guid id, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } v ? Ok(v) : NotFound();
    [HttpPost] public async Task<ActionResult<TedarikciDto>> Olustur([FromBody] TedarikciOlusturDto dto, CancellationToken ct) { var v = await svc.OlusturAsync(dto, ct); return CreatedAtAction(nameof(Getir), new { id = v.Id }, v); }
    [HttpPut("{id:guid}")] public async Task<ActionResult<TedarikciDto>> Guncelle(Guid id, [FromBody] TedarikciGuncelleDto dto, CancellationToken ct) => await svc.GuncelleAsync(id, dto, ct) is { } v ? Ok(v) : NotFound();
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Sil(Guid id, CancellationToken ct) => await svc.YumusakSilAsync(id, ct) ? NoContent() : NotFound();
}
