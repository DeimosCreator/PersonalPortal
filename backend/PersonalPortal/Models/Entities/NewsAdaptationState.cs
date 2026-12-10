namespace PersonalPortal.Models.Entities;

public class NewsAdaptationState
{
    public int Id { get; set; }
    public string ProfileKey { get; set; } = string.Empty;

    public double InterestMatchWeight { get; set; } = 30.0;
    public double RecencyWeight { get; set; } = 15.0;
    public double ProfileAffinityWeight { get; set; } = 5.0;

    public Dictionary<string, double> CategoryAdjustments { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, double> SourceAdjustments { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, double> KeywordAdjustments { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public int PositiveFeedbackCount { get; set; }
    public int NegativeFeedbackCount { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}