using PersonalPortal.Models.Enums;

namespace PersonalPortal.Models.Entities;

public class NewsFeedback
{
    public int Id { get; set; }
    public string ProfileKey { get; set; } = string.Empty;
    public string ArticleId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string SourceName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public FeedbackReaction Reaction { get; set; }
    public List<string> Keywords { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}