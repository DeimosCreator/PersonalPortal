namespace PersonalPortal.Models.Entities;

public class HabitCompletion
{
    public int Id { get; set; }
    public int HabitId { get; set; }
    public DateOnly CompletedDate { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

    public Habit Habit { get; set; } = null!;
}