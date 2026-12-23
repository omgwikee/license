using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Контроллеры (для /api/license-requests) и Swagger для Development.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + Npgsql: строка подключения по ключу ConnectionStrings:Default.
// Настоящий пароль — в user-secrets (вне репозитория), не в appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// DI: сервис правил — Scoped (потому что DbContext — Scoped; был Singleton в ЛР7,
// когда данные жили в памяти). Контроллер по-прежнему не создаёт сервис через new.
builder.Services.AddScoped<ILicenseRequestService, LicenseRequestService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Служебные адреса каркаса из ЛР7 (liveness и сведения).
app.MapGet("/health", () => Results.Ok("ok"));

app.MapGet("/info", () => Results.Ok(new
{
    app = "Система учёта заявок на лицензии ПО",
    environment = app.Environment.EnvironmentName,
    lab = "ЛР10: EF Core + PostgreSQL"
}));

app.Run();
