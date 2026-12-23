using backend.Models;

namespace backend.Services;

public interface ILicenseRequestService
{
    LicenseRequestResponse Create(string title, int productId, string description, int createdByUserId);
    IReadOnlyList<LicenseRequestResponse> GetAll();
    LicenseRequestResponse? GetById(int id);
    LicenseRequestResponse? Assign(int id, int assigneeUserId);
    // null → запись не найдена; "conflict" → нарушение правила процесса; строка → успех.
    object? ChangeStatus(int id, string status, int userId);
}

// Ответ-структура сервиса (внутренняя); контроллер мапит её в DTO ответа.
public record LicenseRequestResponse(
    int Id, string Number, string Title, string Description,
    string Status, int ProductId, int CreatedByUserId, int? AssigneeUserId);
