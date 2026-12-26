using System.ComponentModel.DataAnnotations.Schema;

namespace university.ai.assistant.Data;

public class User
{
    public int ID { get; set; }
    public int ID_Role { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }

    [ForeignKey(nameof(ID_Role))]
    public Role Role { get; set; } = null!;
}