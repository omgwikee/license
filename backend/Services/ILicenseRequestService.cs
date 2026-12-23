using backend.Data;
using backend.Models;

namespace backend.Services;

public record LicenseRequestResponse(
    int Id,
    string Number,
    string Title,
    string Description,
    string Status,
    int ProductId,
    string ProductName,          // D-01 (ЛР13): имя справочника вместо голого productId
    int CreatedByUserId,
    string CreatedByUserName,    // D-02: ФИО создателя
    int? AssigneeUserId,
    string? AssigneeUserName);   // D-02: ФИО исполнителя вместо голого id

public interface ILicenseRequestService
{
    LicenseRequestResponse Create(string title, int productId, string description, int createdByUserId);
    IReadOnlyList<LicenseRequestResponse> GetAll();
    LicenseRequestResponse? GetById(int id);
    LicenseRequestResponse? Assign(int id, int assigneeUserId);
    // null → запись не найдена; "conflict" → 409; "forbidden" → 403; строка → успех.
    object? ChangeStatus(int id, string status, int userId);
}
