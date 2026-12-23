using System.Security.Cryptography;
using backend.Data;
using backend.Models;

namespace backend.Auth;

// Учебный хэшер паролей на основе PBKDF2 (Rfc2898DeriveBytes) — проверенный
// алгоритм с солью и итерациями, аналог PasswordHasher из ASP.NET Identity.
// НЕ самописная схема «сложить буквы»: соль уникальна для каждого пароля,
// итераций 100 000, формат: iterations.salt.hash (Base64 внутри).
public static class PasswordHasher
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('.', 3);
        if (parts.Length != 3) return false;
        var iterations = int.Parse(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}

// Роли из ЛР1: Teacher создаёт и назначает, SoftwareAdmin меняет статус своих, Manager смотрит.
public static class Roles
{
    public const string Teacher = "Teacher";
    public const string SoftwareAdmin = "SoftwareAdmin";
    public const string Manager = "Manager";
}

// Сервис аутентификации: проверка пароля и выдача JWT с claim'ами id и роли.
public interface IAuthService
{
    string? Login(string login, string password);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtSettings _settings;

    // Настроенный JwtSettings (с ключом из user-secrets) приходит как singleton из Program.cs.
    public AuthService(AppDbContext db, JwtSettings settings)
    {
        _db = db;
        _settings = settings;
    }

    public string? Login(string login, string password)
    {
        var user = _db.Users.FirstOrDefault(u => u.Login == login);
        if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return null; // 401 — не аутентифицирован
        }

        var claims = new List<System.Security.Claims.Claim>
        {
            new(System.Security.Claims.ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(System.Security.Claims.ClaimTypes.Role, user.Role),
            new(System.Security.Claims.ClaimTypes.Name, user.Login)
        };

        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(_settings.Key));
        var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

        var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
    }
}
