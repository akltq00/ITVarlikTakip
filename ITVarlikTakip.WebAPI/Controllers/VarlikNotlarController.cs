using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/varliklar/{varlikId:guid}/notlar")]
[Authorize]
public class VarlikNotlarController(IVarlikNotService svc) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<VarlikNotDto>>> Listele(Guid varlikId, CancellationToken ct) => Ok(await svc.VarlikNotlariniGetirAsync(varlikId, ct));
    [HttpGet("{id:guid}")] public async Task<ActionResult<VarlikNotDto>> Getir(Guid varlikId, Guid id, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } v && v.VarlikId == varlikId ? Ok(v) : NotFound();
    [HttpPost] public async Task<ActionResult<VarlikNotDto>> Olustur(Guid varlikId, [FromBody] VarlikNotOlusturDto dto, CancellationToken ct) { var v = await svc.OlusturAsync(varlikId, dto, ct); return CreatedAtAction(nameof(Getir), new { varlikId, id = v.Id }, v); }
    [HttpPut("{id:guid}")] public async Task<ActionResult<VarlikNotDto>> Guncelle(Guid varlikId, Guid id, [FromBody] VarlikNotGuncelleDto dto, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } e && e.VarlikId == varlikId ? await svc.GuncelleAsync(id, dto, ct) is { } v ? Ok(v) : NotFound() : NotFound();
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Sil(Guid varlikId, Guid id, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } e && e.VarlikId == varlikId && await svc.YumusakSilAsync(id, ct) ? NoContent() : NotFound();
}
