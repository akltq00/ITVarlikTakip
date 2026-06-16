using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/kategoriler")]
[Authorize]
public class KategorilerController(IKategoriService svc) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<KategoriDto>>> Tumunu(CancellationToken ct) => Ok(await svc.TumunuGetirAsync(ct));
    [HttpGet("{id:guid}")] public async Task<ActionResult<KategoriDto>> Getir(Guid id, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } v ? Ok(v) : NotFound();
    [HttpPost] public async Task<ActionResult<KategoriDto>> Olustur([FromBody] KategoriOlusturDto dto, CancellationToken ct) { var v = await svc.OlusturAsync(dto, ct); return CreatedAtAction(nameof(Getir), new { id = v.Id }, v); }
    [HttpPut("{id:guid}")] public async Task<ActionResult<KategoriDto>> Guncelle(Guid id, [FromBody] KategoriGuncelleDto dto, CancellationToken ct) => await svc.GuncelleAsync(id, dto, ct) is { } v ? Ok(v) : NotFound();
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Sil(Guid id, CancellationToken ct) => await svc.YumusakSilAsync(id, ct) ? NoContent() : NotFound();
}
