using System.Text;
using backend.Auth;
using backend.Data;
using backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Контроллеры и Swagger.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Swagger: кнопка Authorize для JWT (Bearer ...).
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Вставьте токен из POST /api/auth/login"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// EF Core + Npgsql (ЛР10).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// ЛР12: CORS — разрешён ТОЛЬКО origin фронтенда (не *). Порт 5173 = клиент со схемы ЛР2.
const string FrontendCorsPolicy = "Frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ЛР11: JWT-аутентификация. Секрет подписи — в user-secrets (Jwt:Key), не в Git.
var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
var jwtSettings = jwtSection.Get<JwtSettings>() ?? new JwtSettings();
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "Jwt:Key не задан: пропишите секрет в user-secrets (dotnet user-secrets set \"Jwt:Key\" \"<случайный ключ, не короче 32 символов>\"). Секрет подписи JWT не хранится в коде (ревью 11.1).");
}
jwtSettings.Key = jwtKey;
builder.Services.AddSingleton(jwtSettings);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateLifetime = true
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IAuthService, AuthService>();

// DI: сервис правил (EF Core, PostgreSQL). Контроллер не создаёт его через new.
builder.Services.AddScoped<ILicenseRequestService, LicenseRequestService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendCorsPolicy); // до Authentication/Authorization

app.UseAuthentication(); // кто ты (401)
app.UseAuthorization();  // можно ли тебе (403)

app.MapControllers();

// Служебные адреса из ЛР7 (liveness) — без аутентификации.
app.MapGet("/health", () => Results.Ok("ok")).AllowAnonymous();
app.MapGet("/info", () => Results.Ok(new
{
    app = "Система учёта заявок на лицензии ПО",
    environment = app.Environment.EnvironmentName,
    lab = "ЛР12: сквозная сборка Vue + API + PostgreSQL"
})).AllowAnonymous();

app.Run();
