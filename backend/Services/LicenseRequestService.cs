using backend.Data;
using backend.Models;

namespace backend.Services;

// Правила процесса — здесь, как в ЛР8. Изменился только источник данных:
// вместо List<> в памяти — AppDbContext (EF Core, PostgreSQL). Контроллер не менялся.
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
        return ToResponse(request);
    }

    public IReadOnlyList<LicenseRequestResponse> GetAll()
    {
        // LINQ ниже = SELECT ... FROM license_requests ORDER BY id:
        return _db.LicenseRequests
            .OrderBy(r => r.Id)
            .Select(ToResponseExpr)
            .ToList();
    }

    public LicenseRequestResponse? GetById(int id)
    {
        // LINQ = SELECT ... WHERE id = {id}: null → контроллер вернёт 404.
        var item = _db.LicenseRequests.FirstOrDefault(r => r.Id == id);
        return item is null ? null : ToResponse(item);
    }

    public LicenseRequestResponse? Assign(int id, int assigneeUserId)
    {
        var item = _db.LicenseRequests.FirstOrDefault(r => r.Id == id);
        if (item is null) return null; // 404

        item.AssigneeUserId = assigneeUserId;
        // Статус при назначении НЕ меняется (ФТ-7 из ЛР1).
        _db.SaveChanges(); // UPDATE license_requests SET assignee_user_id = ...
        _logger.LogInformation("LicenseRequest assigned; id={Id}; assigneeUserId={Assignee}", id, assigneeUserId);
        return ToResponse(item);
    }

    public object? ChangeStatus(int id, string status, int userId)
    {
        var item = _db.LicenseRequests.FirstOrDefault(r => r.Id == id);
        if (item is null) return null; // 404

        // Правила процесса (ЛР11): различаем 409 и 403.
        if (status == "InProgress" || status == "Closed")
        {
            // Правило процесса: в работу/закрыть — только с назначенным исполнителем → 409.
            if (item.AssigneeUserId is null)
            {
                return "conflict"; // 409
            }
            // Чужая запись: исполнитель другой → 403 (личность известна, действие не её).
            if (item.AssigneeUserId != userId)
            {
                return "forbidden"; // 403
            }
        }

        item.Status = status;
        _db.SaveChanges(); // UPDATE license_requests SET status = ...
        _logger.LogInformation("LicenseRequest status changed; id={Id}; status={Status}; userId={UserId}", id, status, userId);
        return ToResponse(item);
    }

    private static LicenseRequestResponse ToResponse(LicenseRequest item) =>
        new(item.Id, item.Number, item.Title, item.Description, item.Status, item.ProductId, item.CreatedByUserId, item.AssigneeUserId);

    private static System.Linq.Expressions.Expression<Func<LicenseRequest, LicenseRequestResponse>> ToResponseExpr =>
        item => new LicenseRequestResponse(item.Id, item.Number, item.Title, item.Description, item.Status, item.ProductId, item.CreatedByUserId, item.AssigneeUserId);
}
