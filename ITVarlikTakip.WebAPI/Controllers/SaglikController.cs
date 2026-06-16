using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITVarlikTakip.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class SaglikController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { durum = "Çalışıyor", zaman = DateTime.UtcNow });
}
