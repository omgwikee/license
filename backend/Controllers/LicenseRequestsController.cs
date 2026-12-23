using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

// Контроллер — тонкий: принимает HTTP, вызывает сервис, возвращает ответ.
// Операции с заявками (POST/GET по договору API из ЛР2) появятся в ЛР8.
[ApiController]
[Route("api/license-requests")]
public class LicenseRequestsController : ControllerBase
{
    private readonly ILicenseRequestService _service;

    // DI: сервис приходит из Program.cs, не создаётся через new.
    public LicenseRequestsController(ILicenseRequestService service)
    {
        _service = service;
    }

    // Тестовый GET: доказывает, что контроллер подключён и DI работает.
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = _service.Describe() });
    }
}
