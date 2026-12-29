using System.Security.Claims;
using backend.Auth;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

// ЛР11: кто ты (401) и можно ли тебе (403). Роли из ЛР1:
// Teacher — создаёт и назначает; SoftwareAdmin — меняет статус СВОЕЙ заявки; гость — 401.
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

    // Текущий пользователь — из JWT claim, не из заголовка X-User-Id (ЛР11).
    private int GetUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // POST → 201; гость → 401; не Teacher → 403.
    [HttpPost]
    [Authorize(Roles = Roles.Teacher)]
    public IActionResult Create([FromBody] CreateLicenseRequestDto dto)
    {
        try
        {
            var created = _service.Create(dto.Title, dto.ProductId, dto.Description, GetUserId());
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateLicenseRequest failed; productId={ProductId}; error={ErrorType}", dto.ProductId, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Не удалось обработать запрос");
        }
    }

    // Список — для любого вошедшего (гость → 401). Пустой список — 200 и [].
    [HttpGet]
    [Authorize]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public IActionResult GetById(int id)
    {
        var item = _service.GetById(id);
        return item is null ? NotFound() : Ok(item);
    }

    // Назначение — право Teacher (диспетчерская роль из ЛР1). Исполнитель → 403.
    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = Roles.Teacher)]
    public IActionResult Assign(int id, [FromBody] AssigneeDto dto)
    {
        var updated = _service.Assign(id, dto.AssigneeUserId);
        if (updated is null)
        {
            _logger.LogWarning("Assign not found; id={Id}", id);
            return NotFound();
        }
        return Ok(updated);
    }

    // Статус: вошедший (401 если нет); запреты различает сервис:
    // нет исполнителя → 409; чужая запись → 403; успех → 200.
    [HttpPatch("{id:int}/status")]
    [Authorize]
    public IActionResult ChangeStatus(int id, [FromBody] StatusDto dto)
    {
        var result = _service.ChangeStatus(id, dto.Status, GetUserId());
        if (result is null)
        {
            _logger.LogWarning("ChangeStatus not found; id={Id}", id);
            return NotFound();
        }
        if (result is "badstatus")
        {
            return Problem(statusCode: 400, title: "Недопустимый статус",
                detail: "Статус должен быть одним из: New, InProgress, Closed, Cancelled");
        }
        if (result is "conflict")
        {
            return Problem(statusCode: 409, title: "Действие противоречит состоянию процесса",
                detail: "Нельзя менять статус заявки без назначенного исполнителя");
        }
        if (result is "forbidden")
        {
            return Problem(statusCode: 403, title: "Действие запрещено",
                detail: "Статус меняет только назначенный исполнитель этой заявки");
        }
        return Ok(result);
    }
}
