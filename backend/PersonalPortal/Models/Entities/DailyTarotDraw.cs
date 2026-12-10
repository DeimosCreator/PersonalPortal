namespace PersonalPortal.Models.Entities;

public class DailyTarotDraw
{
    public int Id { get; set; }
    public string ProfileKey { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string CardId { get; set; } = string.Empty;
    public string CardName { get; set; } = string.Empty;
    public string ArcanaNumber { get; set; } = string.Empty;
    public bool IsReversed { get; set; }
    public string Meaning { get; set; } = string.Empty;
    public string Advice { get; set; } = string.Empty;
    public int DrawCount { get; set; } = 1;
    public DateTime DrawnAt { get; set; } = DateTime.UtcNow;
}