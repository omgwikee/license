namespace backend.Models;

// Пользователь (создатель/исполнитель/руководитель) — таблица users из ЛР9.
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // Teacher | SoftwareAdmin | Manager
    // Хэш пароля (PBKDF2 с солью), НЕ исходный текст и не Base64-«шифр».
    public string PasswordHash { get; set; } = string.Empty;
}
