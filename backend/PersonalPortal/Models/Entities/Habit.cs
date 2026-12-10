namespace PersonalPortal.Models.Entities;

public class Habit
{
    public int Id { get; set; }
    public string ProfileKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "Общее";
    public string Color { get; set; } = "#10B981";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<HabitCompletion> Completions { get; set; } = [];
}