namespace backend.Models;

// Справочник ролей (замечание ревью 9.3): код — английский (как в API), name_ru — русская подпись.
// FK на code из users.role вместо CHECK-ограничения.
public class Role
{
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
}
