using backend.Data;
using backend.Models;

namespace backend.Services;

// Правила процесса — здесь, как в ЛР8/ЛР10. Хранение: PostgreSQL через EF Core.
// Чтение всегда через проекцию (JOIN со справочником и пользователями): в ответе
// productName и ФИО вместо голых id — дефекты D-01/D-02 из ЛР12.
public class LicenseRequestService : ILicenseRequestService
{
    private readonly AppDbContext _db;
    private readonly ILogger<LicenseRequestService> _logger;

    public LicenseRequestService(AppDbContext db, ILogger<LicenseRequestService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public LicenseRequestResponse Create(string title, int productId, string description, int createdByUserId)
    {
        // Учебный сбой (Development-only): тема с "!!" в начале — для демонстрации безопасного 500 и лога.
        if (title.StartsWith("!!"))
        {
            throw new InvalidOperationException("Учебный сбой сервиса (демонстрация ЛР8)");
        }

        var request = new LicenseRequest
        {
            Title = title,
            Description = description,
            Status = "New", // статус всегда задаёт сервер
            ProductId = productId,
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.LicenseRequests.Add(request);
        _db.SaveChanges(); // EF сгенерирует id (identity)

        // Человеческий номер — из серверного id (не клиентский).
        request.Number = $"ЗЛ-{100 + request.Id}";
        _db.SaveChanges();

        _logger.LogInformation("LicenseRequest created; id={Id}; number={Number}", request.Id, request.Number);
        // Перечитываем через проекцию: имена продукта/пользователей загружены из БД.
        return GetById(request.Id)!;
    }

    public IReadOnlyList<LicenseRequestResponse> GetAll()
    {
        // LINQ ниже = SELECT ... JOIN software_products JOIN users ORDER BY id:
        return _db.LicenseRequests
            .OrderBy(r => r.Id)
            .Select(ToResponseExpr)
            .ToList();
    }

    public LicenseRequestResponse? GetById(int id)
    {
        // LINQ = SELECT ... WHERE id = {id}: null → контроллер вернёт 404.
        return _db.LicenseRequests
            .Where(r => r.Id == id)
            .Select(ToResponseExpr)
            .FirstOrDefault();
    }

    public LicenseRequestResponse? Assign(int id, int assigneeUserId)
    {
        var item = _db.LicenseRequests.FirstOrDefault(r => r.Id == id);
        if (item is null) return null; // 404

        item.AssigneeUserId = assigneeUserId;
        // Статус при назначении НЕ меняется (ФТ-7 из ЛР1).
        _db.SaveChanges(); // UPDATE license_requests SET assignee_user_id = ...
        _logger.LogInformation("LicenseRequest assigned; id={Id}; assigneeUserId={Assignee}", id, assigneeUserId);
        return GetById(id); // проекция: имена загружены
    }

    public object? ChangeStatus(int id, string status, int userId)
    {
        var item = _db.LicenseRequests.FirstOrDefault(r => r.Id == id);
        if (item is null) return null; // 404

        // Ревью 11.2 (КРИТИЧНО): серверная проверка прав для ЛЮБОЙ смены статуса
        // (docs/role-matrix.md). Статус меняет только назначенный исполнитель;
        // Teacher и Manager — 403, чужая запись — 403, без исполнителя — 409.
        if (status is not ("New" or "InProgress" or "Closed" or "Cancelled"))
        {
            return "badstatus"; // 400: недопустимое значение статуса
        }
        var changer = _db.Users.Find(userId);
        if (changer is null || changer.Role != "SoftwareAdmin")
        {
            return "forbidden"; // 403: менять статус может только администратор ПО
        }
        if (item.AssigneeUserId is null)
        {
            return "conflict"; // 409: правило процесса — без исполнителя статус не меняется
        }
        if (item.AssigneeUserId != userId)
        {
            return "forbidden"; // 403: чужая запись
        }

        item.Status = status;
        _db.SaveChanges(); // UPDATE license_requests SET status = ...
        _logger.LogInformation("LicenseRequest status changed; id={Id}; status={Status}; userId={UserId}", id, status, userId);
        return GetById(id); // проекция: имена загружены
    }

    private static LicenseRequestResponse ToResponse(LicenseRequest item) =>
        new(item.Id, item.Number, item.Title, item.Description, item.Status,
            item.ProductId, item.Product.Name, item.CreatedByUserId, item.CreatedByUser.FullName,
            item.AssigneeUserId, item.AssigneeUser != null ? item.AssigneeUser.FullName : null);

    private static System.Linq.Expressions.Expression<Func<LicenseRequest, LicenseRequestResponse>> ToResponseExpr =>
        item => new LicenseRequestResponse(
            item.Id, item.Number, item.Title, item.Description, item.Status,
            item.ProductId, item.Product.Name, item.CreatedByUserId, item.CreatedByUser.FullName,
            item.AssigneeUserId, item.AssigneeUser != null ? item.AssigneeUser.FullName : null);
}
