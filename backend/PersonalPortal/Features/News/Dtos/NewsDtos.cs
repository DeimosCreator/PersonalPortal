namespace PersonalPortal.Features.News.Dtos;

public record ScoreFactorResponse(
    string FactorKey,
    string Description,
    double Impact
);

public record ScoredNewsItemResponse(
    string ArticleId,
    string Title,
    string Summary,
    string Url,
    string SourceName,
    string Category,
    DateTime PublishedAtUtc,
    double TotalScore,
    string SelectionSummary,
    List<ScoreFactorResponse> ScoreFactors,
    List<string> Keywords,
    string? UserReaction
);

public record SourceStatusResponse(
    string SourceName,
    string Url,
    bool IsAvailable,
    int ItemsLoaded,
    string? ErrorMessage
);

public record WeightEntryResponse(string Key, double Weight);

public record RecentSignalResponse(
    string ArticleId,
    string Title,
    string SourceName,
    string Category,
    string Reaction,
    DateTime CreatedAt
);

public record AdaptationSnapshotResponse(
    double BaseInterestWeight,
    double BaseRecencyWeight,
    double BaseProfileAffinityWeight,
    int PositiveFeedbackCount,
    int NegativeFeedbackCount,
    List<WeightEntryResponse> CategoryWeights,
    List<WeightEntryResponse> SourceWeights,
    List<WeightEntryResponse> TopKeywordWeights,
    List<RecentSignalResponse> RecentSignals,
    DateTime UpdatedAt
);

public record NewsFeedResponse(
    List<ScoredNewsItemResponse> Items,
    List<SourceStatusResponse> Sources,
    bool HasUnavailableSources,
    bool AllSourcesUnavailable,
    string? WarningMessage,
    AdaptationSnapshotResponse Adaptation,
    DateTime FetchedAtUtc
);