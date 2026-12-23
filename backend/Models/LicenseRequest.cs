namespace backend.Models;

// Сущность заявки на лицензию — таблица license_requests из ЛР9.
// Имена C# (ProductId, CreatedAt) мапятся на snake_case (product_id, created_at) в AppDbContext.
public class LicenseRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New";
    public DateTimeOffset CreatedAt { get; set; }
    public int ProductId { get; set; }
    public SoftwareProduct Product { get; set; } = null!;
    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public int? AssigneeUserId { get; set; }
    public User? AssigneeUser { get; set; }
}
