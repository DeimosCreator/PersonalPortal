using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.News.GetPersonalizedNews;
using PersonalPortal.Models.Entities;
using PersonalPortal.Services;

namespace PersonalPortal.Features.News.SubmitNewsFeedback;

public class SubmitNewsFeedbackCommandHandler(
    AppDbContext db,
    IRssNewsProvider rssProvider,
    INewsScoringService scoringService) : IRequestHandler<SubmitNewsFeedbackCommand, SubmitNewsFeedbackResult>
{
    public async Task<SubmitNewsFeedbackResult> Handle(
        SubmitNewsFeedbackCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ArticleId))
        {
            return new SubmitNewsFeedbackResult(false, ErrorMessage: "Не указан идентификатор новости.");
        }

        var batch = await rssProvider.GetNewsAsync(false, cancellationToken);
        var article = batch.Articles.FirstOrDefault(a =>
            string.Equals(a.ArticleId, request.ArticleId, StringComparison.OrdinalIgnoreCase));

        var title = article?.Title ?? request.FallbackTitle ?? "Новость";
        var sourceName = article?.SourceName ?? request.FallbackSourceName;
        var category = article?.Category ?? request.FallbackCategory;
        var keywords = article?.Keywords ?? request.FallbackKeywords ?? [];

        if (string.IsNullOrWhiteSpace(sourceName) || string.IsNullOrWhiteSpace(category))
        {
            return new SubmitNewsFeedbackResult(
                false,
                ErrorMessage: "Новость не найдена в текущей ленте. Обновите ленту и попробуйте снова.");
        }

        var state = await db.NewsAdaptationStates
            .FirstOrDefaultAsync(a => a.ProfileKey == request.ProfileKey, cancellationToken);

        if (state == null)
        {
            state = new NewsAdaptationState { ProfileKey = request.ProfileKey };
            db.NewsAdaptationStates.Add(state);
        }

        var existing = await db.NewsFeedbacks
            .FirstOrDefaultAsync(
                f => f.ProfileKey == request.ProfileKey && f.ArticleId == request.ArticleId,
                cancellationToken);

        string? appliedReaction;

        if (existing == null)
        {
            // Новая реакция
            var newFeedback = new NewsFeedback
            {
                ProfileKey = request.ProfileKey,
                ArticleId = request.ArticleId,
                Title = title,
                SourceName = sourceName,
                Category = category,
                Reaction = request.Reaction,
                Keywords = keywords,
                CreatedAt = DateTime.UtcNow
            };
            db.NewsFeedbacks.Add(newFeedback);

            scoringService.ApplyReaction(state, sourceName, category, keywords, request.Reaction, direction: +1);
            appliedReaction = request.Reaction.ToString();
        }
        else if (existing.Reaction == request.Reaction)
        {
            // Повторное нажатие той же кнопки — снимаем голос и откатываем веса
            scoringService.ApplyReaction(state, existing.SourceName, existing.Category, existing.Keywords, existing.Reaction, direction: -1);
            db.NewsFeedbacks.Remove(existing);
            appliedReaction = null;
        }
        else
        {
            // Переключение реакции: откатываем старую, применяем новую
            scoringService.ApplyReaction(state, existing.SourceName, existing.Category, existing.Keywords, existing.Reaction, direction: -1);
            existing.Reaction = request.Reaction;
            existing.CreatedAt = DateTime.UtcNow;
            scoringService.ApplyReaction(state, existing.SourceName, existing.Category, existing.Keywords, request.Reaction, direction: +1);
            appliedReaction = request.Reaction.ToString();
        }

        await db.SaveChangesAsync(cancellationToken);

        var feedbacks = await db.NewsFeedbacks
            .AsNoTracking()
            .Where(f => f.ProfileKey == request.ProfileKey)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(cancellationToken);

        return new SubmitNewsFeedbackResult(
            true,
            AppliedReaction: appliedReaction,
            Adaptation: GetPersonalizedNewsQueryHandler.BuildSnapshot(state, feedbacks));
    }
}