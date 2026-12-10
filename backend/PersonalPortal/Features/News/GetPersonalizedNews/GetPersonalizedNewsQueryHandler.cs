using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.News.Dtos;
using PersonalPortal.Models.Entities;
using PersonalPortal.Services;

namespace PersonalPortal.Features.News.GetPersonalizedNews;

public class GetPersonalizedNewsQueryHandler(
    AppDbContext db,
    IRssNewsProvider rssProvider,
    INewsScoringService scoringService) : IRequestHandler<GetPersonalizedNewsQuery, NewsFeedResponse>
{
    public async Task<NewsFeedResponse> Handle(
        GetPersonalizedNewsQuery request,
        CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProfileKey == request.ProfileKey, cancellationToken);

        var state = await db.NewsAdaptationStates
            .FirstOrDefaultAsync(a => a.ProfileKey == request.ProfileKey, cancellationToken);

        if (state == null)
        {
            state = new NewsAdaptationState { ProfileKey = request.ProfileKey };
            db.NewsAdaptationStates.Add(state);
            await db.SaveChangesAsync(cancellationToken);
        }

        var feedbacks = await db.NewsFeedbacks
            .AsNoTracking()
            .Where(f => f.ProfileKey == request.ProfileKey)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

        var feedbackByArticle = feedbacks.ToDictionary(f => f.ArticleId, StringComparer.OrdinalIgnoreCase);

        var batch = await rssProvider.GetNewsAsync(request.ForceRefresh, cancellationToken);
        var nowUtc = DateTime.UtcNow;

        var scoredItems = scoringService.ScoreAndRank(
            batch.Articles,
            profile,
            state,
            feedbackByArticle,
            nowUtc);

        var unavailable = batch.Sources.Where(s => !s.IsAvailable).ToList();
        var allUnavailable = batch.Sources.Count > 0 && unavailable.Count == batch.Sources.Count;

        string? warning = null;
        if (allUnavailable)
        {
            warning = "Все новостные источники сейчас недоступны. Проверьте интернет-соединение и попробуйте обновить позже.";
        }
        else if (unavailable.Count > 0)
        {
            var names = string.Join(", ", unavailable.Select(s => s.SourceName));
            warning = $"Часть источников временно недоступна: {names}. Показаны новости из остальных источников.";
        }

        return new NewsFeedResponse(
            Items: scoredItems,
            Sources: batch.Sources.Select(s =>
                new SourceStatusResponse(s.SourceName, s.Url, s.IsAvailable, s.ItemsLoaded, s.ErrorMessage)).ToList(),
            HasUnavailableSources: unavailable.Count > 0,
            AllSourcesUnavailable: allUnavailable,
            WarningMessage: warning,
            Adaptation: BuildSnapshot(state, feedbacks),
            FetchedAtUtc: batch.FetchedAtUtc
        );
    }

    internal static AdaptationSnapshotResponse BuildSnapshot(
        NewsAdaptationState state,
        List<NewsFeedback> feedbacks)
    {
        return new AdaptationSnapshotResponse(
            BaseInterestWeight: state.InterestMatchWeight,
            BaseRecencyWeight: state.RecencyWeight,
            BaseProfileAffinityWeight: state.ProfileAffinityWeight,
            PositiveFeedbackCount: state.PositiveFeedbackCount,
            NegativeFeedbackCount: state.NegativeFeedbackCount,
            CategoryWeights: state.CategoryAdjustments
                .OrderByDescending(kv => Math.Abs(kv.Value))
                .Select(kv => new WeightEntryResponse(kv.Key, kv.Value))
                .ToList(),
            SourceWeights: state.SourceAdjustments
                .OrderByDescending(kv => Math.Abs(kv.Value))
                .Select(kv => new WeightEntryResponse(kv.Key, kv.Value))
                .ToList(),
            TopKeywordWeights: state.KeywordAdjustments
                .OrderByDescending(kv => Math.Abs(kv.Value))
                .Take(10)
                .Select(kv => new WeightEntryResponse(kv.Key, kv.Value))
                .ToList(),
            RecentSignals: feedbacks
                .OrderByDescending(f => f.CreatedAt)
                .Take(10)
                .Select(f => new RecentSignalResponse(
                    f.ArticleId,
                    f.Title,
                    f.SourceName,
                    f.Category,
                    f.Reaction.ToString(),
                    f.CreatedAt))
                .ToList(),
            UpdatedAt: state.UpdatedAt
        );
    }
}