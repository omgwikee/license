namespace backend.Services;

// Заготовка сервиса: хранит описание состояния, операций с заявками пока нет.
// Полный CRUD не пишем в ЛР7; DELETE на курсе не используется — отмена будет статусом Cancelled.
public class LicenseRequestService : ILicenseRequestService
{
    public string Describe()
    {
        return "Сервис заявок: каркас ЛР7, данные пока не создаются (создание — ЛР8)";
    }
}
