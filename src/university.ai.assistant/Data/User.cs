namespace university.ai.assistant.Data;

public class User
{
    public int ID { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public bool IsDeleted { get; set; }
}