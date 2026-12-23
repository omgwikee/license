using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

// Контроллер тонкий: принял HTTP → вызвал сервис → вернул код по таблице ЛР2.
[ApiController]
[Route("api/license-requests")]
public class LicenseRequestsController : ControllerBase
{
    private readonly ILicenseRequestService _service;
    private readonly ILogger<LicenseRequestsController> _logger;

    public LicenseRequestsController(ILicenseRequestService service, ILogger<LicenseRequestsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // POST /api/license-requests → 201 (+Location), 400 (валидация DTO, автоматическая с [ApiController])
    [HttpPost]
    public IActionResult Create([FromBody] CreateLicenseRequestDto dto)
    {
        try
        {
            var userId = GetUserId();
            var created = _service.Create(dto.Title, dto.ProductId, dto.Description, userId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            // Неожиданный сбой: в лог — операция, ключевые данные, тип ошибки; клиенту — безопасный ProblemDetails.
            _logger.LogError(ex, "CreateLicenseRequest failed; productId={ProductId}; error={ErrorType}", dto.ProductId, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось обработать запрос");
        }
    }

    // GET /api/license-requests → 200, массив (в том числе [])
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET /api/license-requests/{id} → 200 или 404
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = _service.GetById(id);
        return item is null ? NotFound() : Ok(item);
    }

    // PATCH /api/license-requests/{id}/assignee → 200, 404
    [HttpPatch("{id:int}/assignee")]
    public IActionResult Assign(int id, [FromBody] AssigneeDto dto)
    {
        var userId = GetUserId();
        var updated = _service.Assign(id, dto.AssigneeUserId);
        if (updated is null)
        {
            _logger.LogWarning("Assign not found; id={Id}; requestedBy={UserId}", id, userId);
            return NotFound();
        }
        return Ok(updated);
    }

    // PATCH /api/license-requests/{id}/status → 200, 404, 409
    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, [FromBody] StatusDto dto)
    {
        var userId = GetUserId();
        var result = _service.ChangeStatus(id, dto.Status, userId);
        if (result is null)
        {
            _logger.LogWarning("ChangeStatus not found; id={Id}; requestedBy={UserId}", id, userId);
            return NotFound();
        }
        if (result is "conflict")
        {
            // Правило процесса нарушено — 409, не 400.
            return Problem(statusCode: 409, title: "Действие противоречит состоянию процесса",
                detail: "Нельзя перевести в InProgress без назначенного исполнителя (или не исполнителю)");
        }
        return Ok(result);
    }

    // Кто «пользователь» сегодня: заголовок X-User-Id (настоящая авторизация — ЛР11).
    private int GetUserId()
    {
        var raw = Request.Headers["X-User-Id"].FirstOrDefault();
        return int.TryParse(raw, out var id) ? id : 0;
    }
}
