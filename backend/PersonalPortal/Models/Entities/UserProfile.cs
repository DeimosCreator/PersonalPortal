namespace PersonalPortal.Models.Entities;

public class UserProfile
{
    public int Id { get; set; }
    public string ProfileKey { get; set; } = string.Empty;
    public string DisplayName { get; set; } = "Пользователь";
    public DateOnly? BirthDate { get; set; }
    public List<string> Interests { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}