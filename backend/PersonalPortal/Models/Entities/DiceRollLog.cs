namespace PersonalPortal.Models.Entities;

public class DiceRollLog
{
    public int Id { get; set; }
    public string ProfileKey { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int Sides { get; set; } = 6;
    public int Value { get; set; }
    public string Interpretation { get; set; } = string.Empty;
    public DateTime RolledAt { get; set; } = DateTime.UtcNow;
}