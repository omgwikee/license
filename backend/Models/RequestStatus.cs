namespace backend.Models;

// Справочник статусов заявки (замечание ревью 9.3): код — английский (New/InProgress/...),
// name_ru — русская подпись для UI. FK на code из license_requests.status вместо CHECK.
public class RequestStatus
{
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
}
