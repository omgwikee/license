using backend.Models;

namespace backend.Services;

// Правила процесса живут здесь, не в контроллере. Хранение — список в памяти
// (после перезапуска пусто; PostgreSQL появится в ЛР10).
public class LicenseRequestService : ILicenseRequestService
{
    private readonly List<LicenseRequest> _items = new();
    private int _nextId = 1;
    private readonly ILogger<LicenseRequestService> _logger;

    public LicenseRequestService(ILogger<LicenseRequestService> logger)
    {
        _logger = logger;
    }

    public LicenseRequestResponse Create(string title, int productId, string description, int createdByUserId)
    {
        // Учебный сбой (Development-only, описан в README): тема с "!!" в начале
        // бросает исключение ПОСЛЕ успешной валидации — для демонстрации безопасного 500 и строки лога.
        if (title.StartsWith("!!"))
        {
            throw new InvalidOperationException("Учебный сбой сервиса (демонстрация ЛР8)");
        }

        var request = new LicenseRequest
        {
            Id = _nextId,
            Number = $"ЗЛ-{100 + _nextId}",
            Title = title,
            Description = description,
            Status = "New", // статус всегда задаёт сервер
            ProductId = productId,
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null // исполнителя при создании нет
        };
        _items.Add(request);
        _nextId += 1;
        _logger.LogInformation("LicenseRequest created; id={Id}; number={Number}", request.Id, request.Number);
        return ToResponse(request);
    }

    public IReadOnlyList<LicenseRequestResponse> GetAll()
    {
        return _items.Select(ToResponse).ToList(); // пустой список — нормальный 200 и []
    }

    public LicenseRequestResponse? GetById(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        return item is null ? null : ToResponse(item); // null → контроллер вернёт 404
    }

    public LicenseRequestResponse? Assign(int id, int assigneeUserId)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return null; // 404

        item.AssigneeUserId = assigneeUserId;
        // Статус при назначении НЕ меняется (ФТ-7 из ЛР1).
        _logger.LogInformation("LicenseRequest assigned; id={Id}; assigneeUserId={Assignee}", id, assigneeUserId);
        return ToResponse(item);
    }

    public object? ChangeStatus(int id, string status, int userId)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return null; // 404

        // Правило процесса (не длина поля!): в работу — только когда исполнитель назначен.
        if (status == "InProgress" && item.AssigneeUserId is null)
        {
            return "conflict"; // 409
        }
        // ЛР11 введёт авторизацию; сегодня «чужой» переход тоже 409 (403 не вводим).
        if (status == "InProgress" && item.AssigneeUserId != userId)
        {
            return "conflict"; // 409
        }

        item.Status = status;
        _logger.LogInformation("LicenseRequest status changed; id={Id}; status={Status}; userId={UserId}", id, status, userId);
        return ToResponse(item);
    }

    private static LicenseRequestResponse ToResponse(LicenseRequest item) =>
        new(item.Id, item.Number, item.Title, item.Description, item.Status, item.ProductId, item.CreatedByUserId, item.AssigneeUserId);
}
