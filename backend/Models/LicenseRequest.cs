namespace backend.Models;

// Сущность заявки на лицензию — то, что хранится (пока в памяти, с ЛР10 — в PostgreSQL).
public class LicenseRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public int ProductId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
}
