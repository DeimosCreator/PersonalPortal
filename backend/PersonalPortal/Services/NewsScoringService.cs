using PersonalPortal.Features.News.Dtos;
using PersonalPortal.Models.Entities;
using PersonalPortal.Models.Enums;

namespace PersonalPortal.Services;

public interface INewsScoringService
{
    List<ScoredNewsItemResponse> ScoreAndRank(
        IReadOnlyList<RawNewsArticle> articles,
        UserProfile? profile,
        NewsAdaptationState state,
        IReadOnlyDictionary<string, NewsFeedback> feedbackByArticle,
        DateTime nowUtc);

    void ApplyReaction(
        NewsAdaptationState state,
        string sourceName,
        string category,
        IEnumerable<string> keywords,
        FeedbackReaction reaction,
        int direction);
}

public class NewsScoringService(IZodiacService zodiacService) : INewsScoringService
{
    public List<ScoredNewsItemResponse> ScoreAndRank(
        IReadOnlyList<RawNewsArticle> articles,
        UserProfile? profile,
        NewsAdaptationState state,
        IReadOnlyDictionary<string, NewsFeedback> feedbackByArticle,
        DateTime nowUtc)
    {
        var interests = profile?.Interests ?? [];
        var interestSet = new HashSet<string>(interests, StringComparer.OrdinalIgnoreCase);

        int? age = profile?.BirthDate is not null
            ? zodiacService.CalculateAge(profile.BirthDate.Value, DateOnly.FromDateTime(nowUtc))
            : null;

        var profilePreferredCategories = GetProfileAffinityCategories(age);

        var scored = new List<ScoredNewsItemResponse>(articles.Count);

        foreach (var article in articles)
        {
            var factors = new List<ScoreFactorResponse>();
            double total = 0;

            // 1. Совпадение с интересами профиля
            if (interestSet.Contains(article.Category))
            {
                var w = state.InterestMatchWeight;
                total += w;
                factors.Add(new ScoreFactorResponse(
                    "interest",
                    $"Совпадение с интересом «{article.Category}»",
                    Math.Round(w, 1)));
            }

            // 2. Учёт возраста из профиля
            if (age.HasValue && profilePreferredCategories.Contains(article.Category))
            {
                var w = state.ProfileAffinityWeight;
                total += w;
                factors.Add(new ScoreFactorResponse(
                    "profile",
                    $"Учтён профиль (возраст {age.Value} лет → тема «{article.Category}»)",
                    Math.Round(w, 1)));
            }

            // 3. Адаптация по категории
            if (state.CategoryAdjustments.TryGetValue(article.Category, out var catAdj) && Math.Abs(catAdj) >= 0.1)
            {
                total += catAdj;
                var text = catAdj > 0
                    ? $"Адаптация: тема «{article.Category}» вам интересна"
                    : $"Адаптация: тема «{article.Category}» понижена вашими оценками";
                factors.Add(new ScoreFactorResponse("category_adaptation", text, Math.Round(catAdj, 1)));
            }

            // 4. Адаптация по источнику
            if (state.SourceAdjustments.TryGetValue(article.SourceName, out var srcAdj) && Math.Abs(srcAdj) >= 0.1)
            {
                total += srcAdj;
                var text = srcAdj > 0
                    ? $"Адаптация: вам нравится источник «{article.SourceName}»"
                    : $"Адаптация: источник «{article.SourceName}» понижен вашими оценками";
                factors.Add(new ScoreFactorResponse("source_adaptation", text, Math.Round(srcAdj, 1)));
            }

            // 5. Адаптация по ключевым словам
            var matchedKeywords = new List<string>();
            double kwSum = 0;
            foreach (var kw in article.Keywords)
            {
                if (state.KeywordAdjustments.TryGetValue(kw, out var kwAdj) && Math.Abs(kwAdj) >= 0.1)
                {
                    kwSum += kwAdj;
                    matchedKeywords.Add(kw);
                }
            }

            kwSum = Math.Clamp(kwSum, -20.0, 25.0);
            if (Math.Abs(kwSum) >= 0.1)
            {
                total += kwSum;
                var kwPreview = string.Join(", ", matchedKeywords.Take(3));
                var text = kwSum > 0
                    ? $"Адаптация по темам ({kwPreview})"
                    : $"Понижено из-за тем ({kwPreview})";
                factors.Add(new ScoreFactorResponse("keyword_adaptation", text, Math.Round(kwSum, 1)));
            }

            // 6. Свежесть новости
            var hoursOld = Math.Max(0, (nowUtc - article.PublishedAtUtc).TotalHours);
            var recency = state.RecencyWeight * Math.Max(0.0, 1.0 - hoursOld / 48.0);
            if (recency >= 0.5)
            {
                total += recency;
                var ageLabel = hoursOld < 1 ? "меньше часа назад" : $"{Math.Round(hoursOld)} ч. назад";
                factors.Add(new ScoreFactorResponse("recency", $"Свежесть ({ageLabel})", Math.Round(recency, 1)));
            }

            // 7. Личная реакция на конкретную статью
            feedbackByArticle.TryGetValue(article.ArticleId, out var existingFeedback);
            if (existingFeedback != null)
            {
                var itemAdj = existingFeedback.Reaction == FeedbackReaction.Interesting ? 10.0 : -40.0;
                total += itemAdj;
                factors.Add(new ScoreFactorResponse(
                    "direct_feedback",
                    existingFeedback.Reaction == FeedbackReaction.Interesting
                        ? "Вы отметили эту новость как «Интересно»"
                        : "Вы отметили эту новость как «Не интересно»",
                    itemAdj));
            }

            var topReason = factors.Count > 0
                ? string.Join(" • ", factors
                    .OrderByDescending(f => Math.Abs(f.Impact))
                    .Take(2)
                    .Select(f => f.Description))
                : "Базовая лента актуальных новостей (выберите интересы в профиле для точного подбора)";

            scored.Add(new ScoredNewsItemResponse(
                ArticleId: article.ArticleId,
                Title: article.Title,
                Summary: article.Summary,
                Url: article.Url,
                SourceName: article.SourceName,
                Category: article.Category,
                PublishedAtUtc: article.PublishedAtUtc,
                TotalScore: Math.Round(total, 1),
                SelectionSummary: topReason,
                ScoreFactors: factors.OrderByDescending(f => Math.Abs(f.Impact)).ToList(),
                Keywords: article.Keywords,
                UserReaction: existingFeedback?.Reaction.ToString()
            ));
        }

        return scored
            .OrderByDescending(x => x.TotalScore)
            .ThenByDescending(x => x.PublishedAtUtc)
            .ToList();
    }

    public void ApplyReaction(
        NewsAdaptationState state,
        string sourceName,
        string category,
        IEnumerable<string> keywords,
        FeedbackReaction reaction,
        int direction)
    {
        var sign = reaction == FeedbackReaction.Interesting ? 1 : -1;
        var effectiveDir = sign * direction;

        var catDelta = (sign > 0 ? 12.0 : 15.0) * effectiveDir;
        var srcDelta = (sign > 0 ? 6.0 : 8.0) * effectiveDir;
        var kwDelta = (sign > 0 ? 4.0 : 5.0) * effectiveDir;

        AdjustMap(state.CategoryAdjustments, category, catDelta, -45.0, 45.0);
        AdjustMap(state.SourceAdjustments, sourceName, srcDelta, -25.0, 25.0);

        foreach (var kw in keywords.Take(5))
        {
            AdjustMap(state.KeywordAdjustments, kw, kwDelta, -20.0, 20.0);
        }

        if (direction > 0)
        {
            if (reaction == FeedbackReaction.Interesting) state.PositiveFeedbackCount++;
            else state.NegativeFeedbackCount++;
        }
        else if (direction < 0)
        {
            if (reaction == FeedbackReaction.Interesting) state.PositiveFeedbackCount = Math.Max(0, state.PositiveFeedbackCount - 1);
            else state.NegativeFeedbackCount = Math.Max(0, state.NegativeFeedbackCount - 1);
        }

        state.UpdatedAt = DateTime.UtcNow;
    }

    private static void AdjustMap(
        Dictionary<string, double> map,
        string key,
        double delta,
        double min,
        double max)
    {
        if (string.IsNullOrWhiteSpace(key))
            return;

        map.TryGetValue(key, out var current);
        var next = Math.Clamp(Math.Round(current + delta, 1), min, max);
        if (Math.Abs(next) < 0.05)
            map.Remove(key);
        else
            map[key] = next;
    }

    private static HashSet<string> GetProfileAffinityCategories(int? age)
    {
        if (!age.HasValue)
            return [];

        return age.Value switch
        {
            < 25 => new HashSet<string>(["Игры", "Технологии", "Кино и музыка"], StringComparer.OrdinalIgnoreCase),
            <= 45 => new HashSet<string>(["Технологии", "Финансы", "Наука", "Здоровье"], StringComparer.OrdinalIgnoreCase),
            _ => new HashSet<string>(["Здоровье", "Финансы", "Наука", "Космос"], StringComparer.OrdinalIgnoreCase)
        };
    }
}