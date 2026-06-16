using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/varliklar/{varlikId:guid}/ozel-alanlar")]
[Authorize]
public class VarlikOzelAlanlarController(IVarlikOzelAlanService svc) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<VarlikOzelAlanDto>>> Listele(Guid varlikId, CancellationToken ct) => Ok(await svc.VarlikAlanlariniGetirAsync(varlikId, ct));
    [HttpGet("{id:guid}")] public async Task<ActionResult<VarlikOzelAlanDto>> Getir(Guid varlikId, Guid id, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } v && v.VarlikId == varlikId ? Ok(v) : NotFound();
    [HttpPost] public async Task<ActionResult<VarlikOzelAlanDto>> Olustur(Guid varlikId, [FromBody] VarlikOzelAlanOlusturDto dto, CancellationToken ct) { var v = await svc.OlusturAsync(varlikId, dto, ct); return CreatedAtAction(nameof(Getir), new { varlikId, id = v.Id }, v); }
    [HttpPut("{id:guid}")] public async Task<ActionResult<VarlikOzelAlanDto>> Guncelle(Guid varlikId, Guid id, [FromBody] VarlikOzelAlanGuncelleDto dto, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } e && e.VarlikId == varlikId ? await svc.GuncelleAsync(id, dto, ct) is { } v ? Ok(v) : NotFound() : NotFound();
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Sil(Guid varlikId, Guid id, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } e && e.VarlikId == varlikId && await svc.YumusakSilAsync(id, ct) ? NoContent() : NotFound();
}
