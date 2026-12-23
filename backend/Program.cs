using backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Контроллеры (для /api/license-requests в ЛР8) и Swagger для Development.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI: сервис правил регистрируется здесь; контроллер получает его через конструктор,
// а не создаёт через new. Singleton — все запросы видят один общий список в памяти.
// В ЛР10 вместо списка в памяти подставим работу с PostgreSQL, контроллер не меняется.
builder.Services.AddSingleton<ILicenseRequestService, LicenseRequestService>();

var app = builder.Build();

// Swagger доступен в режиме Development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Служебные адреса каркаса (Minimal API допустим для коротких служебных адресов).
// GET /health — только проверка доступности процесса (liveness):
// он НЕ принимает title/productId/description и НЕ доказывает, что создание заявок работает.
app.MapGet("/health", () => Results.Ok("ok"));

// GET /info — имя приложения, среда, учебная пометка.
app.MapGet("/info", () => Results.Ok(new
{
    app = "Система учёта заявок на лицензии ПО",
    environment = app.Environment.EnvironmentName,
    lab = "ЛР7: каркас Web API"
}));

app.Run();
