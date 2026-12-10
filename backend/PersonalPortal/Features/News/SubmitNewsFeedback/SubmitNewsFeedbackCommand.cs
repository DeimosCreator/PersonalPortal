using MediatR;
using PersonalPortal.Features.News.Dtos;
using PersonalPortal.Models.Enums;

namespace PersonalPortal.Features.News.SubmitNewsFeedback;

public record SubmitNewsFeedbackRequest(
    string ArticleId,
    string Reaction,
    string? Title = null,
    string? SourceName = null,
    string? Category = null,
    List<string>? Keywords = null
);

public record SubmitNewsFeedbackResult(
    bool IsSuccess,
    string? AppliedReaction = null,
    AdaptationSnapshotResponse? Adaptation = null,
    string? ErrorMessage = null
);

public record SubmitNewsFeedbackCommand(
    string ProfileKey,
    string ArticleId,
    FeedbackReaction Reaction,
    string? FallbackTitle,
    string? FallbackSourceName,
    string? FallbackCategory,
    List<string>? FallbackKeywords
) : IRequest<SubmitNewsFeedbackResult>;