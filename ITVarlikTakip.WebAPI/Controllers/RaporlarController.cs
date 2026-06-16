using ITVarlikTakip.Application.Abstractions;
using ITVarlikTakip.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/raporlar")]
[Authorize]
public class RaporlarController(IRaporService svc) : ControllerBase
{
    [HttpGet("ozet-panel")] public async Task<ActionResult<OzetPanelDto>> OzetPanel(CancellationToken ct) => Ok(await svc.OzetPanelAsync(ct));
}
