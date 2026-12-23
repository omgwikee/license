using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

// DTO создания: клиент присылает ТОЛЬКО поля, заполняемые человеком.
// id, number, status, assigneeUserId сервер задаёт сам — их во входном DTO нет.
public class CreateLicenseRequestDto
{
    [Required(ErrorMessage = "Тема обязательна")]
    [MinLength(5, ErrorMessage = "Тема: от 5 до 80 символов")]
    [MaxLength(80, ErrorMessage = "Тема: от 5 до 80 символов")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "productId: целое число больше 0")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Описание обязательно")]
    [MinLength(10, ErrorMessage = "Описание: от 10 до 500 символов")]
    [MaxLength(500, ErrorMessage = "Описание: от 10 до 500 символов")]
    public string Description { get; set; } = string.Empty;

    // Кто создаёт — в ЛР11 будет из авторизации, сегодня из заголовка X-User-Id.
    // В DTO его сознательно не включаем: клиент не должен управлять им как полем.
}

// Тело PATCH .../assignee — отдельный адрес, отдельное действие (не «обновить всё»).
public class AssigneeDto
{
    [Range(1, int.MaxValue, ErrorMessage = "assigneeUserId: целое число больше 0")]
    public int AssigneeUserId { get; set; }
}

// Тело PATCH .../status.
public class StatusDto
{
    [Required(ErrorMessage = "status обязателен")]
    [RegularExpression("New|InProgress|Closed|Cancelled", ErrorMessage = "Статус: New, InProgress, Closed, Cancelled")]
    public string Status { get; set; } = string.Empty;
}

// Тело входа (ЛР11).
public class LoginDto
{
    [Required] public string Login { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}
