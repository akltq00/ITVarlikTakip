using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/lisanslar")]
[Authorize]
public class LisanslarController(ILisansService svc) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<LisansDto>>> Tumunu(CancellationToken ct) => Ok(await svc.TumunuGetirAsync(ct));
    [HttpGet("varlik/{varlikId:guid}")] public async Task<ActionResult<IReadOnlyList<LisansDto>>> VarligaGore(Guid varlikId, CancellationToken ct) => Ok(await svc.VarlikLisanslariniGetirAsync(varlikId, ct));
    [HttpGet("{id:guid}")] public async Task<ActionResult<LisansDto>> Getir(Guid id, CancellationToken ct) => await svc.GetirAsync(id, ct) is { } v ? Ok(v) : NotFound();
    [HttpPost] public async Task<ActionResult<LisansDto>> Olustur([FromBody] LisansOlusturDto dto, CancellationToken ct) { var v = await svc.OlusturAsync(dto, ct); return CreatedAtAction(nameof(Getir), new { id = v.Id }, v); }
    [HttpPut("{id:guid}")] public async Task<ActionResult<LisansDto>> Guncelle(Guid id, [FromBody] LisansGuncelleDto dto, CancellationToken ct) => await svc.GuncelleAsync(id, dto, ct) is { } v ? Ok(v) : NotFound();
    [HttpDelete("{id:guid}")] public async Task<IActionResult> Sil(Guid id, CancellationToken ct) => await svc.YumusakSilAsync(id, ct) ? NoContent() : NotFound();
}
