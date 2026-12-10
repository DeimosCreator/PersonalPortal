using System.Net;
using System.Security.Cryptography;
using System.ServiceModel.Syndication;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Extensions.Caching.Memory;

namespace PersonalPortal.Services;

public record RssSourceDefinition(string Name, string Url, string DefaultCategory);

public record RawNewsArticle(
    string ArticleId,
    string Title,
    string Summary,
    string Url,
    string SourceName,
    string Category,
    DateTime PublishedAtUtc,
    List<string> Keywords
);

public record SourceFetchStatus(
    string SourceName,
    string Url,
    bool IsAvailable,
    int ItemsLoaded,
    string? ErrorMessage
);

public record NewsFetchBatch(
    List<RawNewsArticle> Articles,
    List<SourceFetchStatus> Sources,
    DateTime FetchedAtUtc
);

public interface IRssNewsProvider
{
    Task<NewsFetchBatch> GetNewsAsync(bool forceRefresh = false, CancellationToken ct = default);
}

public class RssNewsProvider(
    IHttpClientFactory httpClientFactory,
    IMemoryCache cache,
    ILogger<RssNewsProvider> logger) : IRssNewsProvider
{
    private const string CacheKey = "rss_news_batch_v2";

    private static readonly Regex HtmlTagRegex = new("<.*?>", RegexOptions.Singleline | RegexOptions.Compiled);
    private static readonly Regex WhitespaceRegex = new(@"\s+", RegexOptions.Compiled);
    private static readonly Regex TokenRegex = new(@"[\p{L}\p{N}+]{2,}", RegexOptions.Compiled);

    private static readonly RssSourceDefinition[] Sources =
    [
        new("Habr", "https://habr.com/ru/rss/articles/?fl=ru", "Технологии"),
        new("N+1", "https://nplus1.ru/rss", "Наука"),
        new("Lenta.ru", "https://lenta.ru/rss", "Общее"),
        new("ТАСС", "https://tass.ru/rss/v2.xml", "Общее"),
        new("BBC Tech", "https://feeds.bbci.co.uk/news/technology/rss.xml", "Технологии")
    ];

    private sealed record CategoryRule(string Category, string[] ExactWords, string[] Prefixes);

    private static readonly CategoryRule[] CategoryRules =
    [
        new("Космос",
            ["мкс", "nasa", "spacex", "роскосмос", "луна", "марс"],
            ["космос", "космич", "телескоп", "ракет", "орбит", "спутник", "астроном", "галактик", "экзопланет"]),
        new("Игры",
            ["игры", "игра", "steam", "playstation", "xbox", "nintendo", "rpg", "unity", "unreal", "game", "games"],
            ["гейм", "киберспорт", "инди", "игров"]),
        new("Технологии",
            ["ии", "ai", "openai", "apple", "google", "linux", "python", "dotnet", "c#", "tech", "it", "код"],
            ["технолог", "нейросет", "алгоритм", "программ", "разработ", "кибер", "сервер", "смартфон", "процессор", "software", "робот", "гаджет"]),
        new("Наука",
            ["днк", "мозг", "science", "ран"],
            ["наук", "научн", "учен", "физик", "биолог", "хими", "исследован", "археолог", "квантов", "эволюц", "эксперим"]),
        new("Здоровье",
            ["сон", "зож", "health", "воз"],
            ["здоров", "медицин", "врач", "диет", "витамин", "лекарств", "болезн", "иммун", "психолог", "питан", "клиник"]),
        new("Финансы",
            ["цб", "мвф", "курс", "ввп", "ipo"],
            ["финанс", "эконом", "банк", "рубл", "доллар", "инвест", "акци", "рынок", "нефт", "инфляц", "бизнес", "бюджет", "налог", "крипто", "ставк"]),
        new("Кино и музыка",
            ["кино", "фильм", "театр", "оскар", "трек"],
            ["сериал", "актер", "актёр", "режиссер", "режиссёр", "музык", "альбом", "концерт", "фестивал", "премьер"]),
        new("Спорт",
            ["спорт", "матч", "гол", "кхл", "рпл", "нхл", "нба", "уефа", "фифа"],
            ["футбол", "хоккей", "теннис", "чемпион", "олимпи", "турнир", "тренер", "лига", "сборн"])
    ];

    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "что", "как", "для", "или", "при", "над", "под", "без", "про", "это", "все", "его", "она",
        "они", "уже", "еще", "был", "была", "были", "будет", "после", "через", "между", "более",
        "the", "and", "for", "with", "from", "that", "this", "have", "into", "about", "new"
    };

    public async Task<NewsFetchBatch> GetNewsAsync(bool forceRefresh = false, CancellationToken ct = default)
    {
        if (!forceRefresh && cache.TryGetValue(CacheKey, out NewsFetchBatch? cached) && cached != null)
        {
            return cached;
        }

        var tasks = Sources.Select(source => FetchSingleSourceAsync(source, ct));
        var results = await Task.WhenAll(tasks);

        var articles = results
            .SelectMany(r => r.Articles)
            .GroupBy(a => a.ArticleId)
            .Select(g => g.First())
            .OrderByDescending(a => a.PublishedAtUtc)
            .Take(40)
            .ToList();

        var statuses = results.Select(r => r.Status).ToList();
        var batch = new NewsFetchBatch(articles, statuses, DateTime.UtcNow);

        if (articles.Count > 0)
        {
            cache.Set(CacheKey, batch, TimeSpan.FromMinutes(5));
        }

        return batch;
    }

    private async Task<(List<RawNewsArticle> Articles, SourceFetchStatus Status)> FetchSingleSourceAsync(
        RssSourceDefinition source,
        CancellationToken ct)
    {
        try
        {
            using var client = httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(7);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; PersonalPortal/1.0)");

            await using var stream = await client.GetStreamAsync(source.Url, ct);
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Ignore,
                Async = true
            };

            using var reader = XmlReader.Create(stream, settings);
            var feed = SyndicationFeed.Load(reader);

            var items = new List<RawNewsArticle>();
            foreach (var item in feed.Items.Take(12))
            {
                try
                {
                    var title = CleanText(item.Title?.Text);
                    if (string.IsNullOrWhiteSpace(title))
                        continue;

                    var link = item.Links.FirstOrDefault()?.Uri?.ToString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(link))
                        continue;

                    var rawSummary = item.Summary?.Text
                                     ?? (item.Content as TextSyndicationContent)?.Text
                                     ?? string.Empty;
                    var summary = Truncate(CleanText(rawSummary), 220);

                    var published = item.PublishDate != DateTimeOffset.MinValue
                        ? item.PublishDate.UtcDateTime
                        : item.LastUpdatedTime != DateTimeOffset.MinValue
                            ? item.LastUpdatedTime.UtcDateTime
                            : DateTime.UtcNow;

                    var feedTags = item.Categories
                        .Select(c => c.Name)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .ToList();

                    var combinedText = $"{title} {summary} {string.Join(' ', feedTags)}";
                    var category = ClassifyCategory(combinedText, source.DefaultCategory);
                    var keywords = ExtractKeywords(title, feedTags);
                    var articleId = ComputeArticleId(link);

                    items.Add(new RawNewsArticle(
                        articleId,
                        title,
                        summary,
                        link,
                        source.Name,
                        category,
                        published,
                        keywords));
                }
                catch (Exception itemEx)
                {
                    logger.LogDebug(itemEx, "Пропущен некорректный элемент RSS из {Source}", source.Name);
                }
            }

            return (items, new SourceFetchStatus(source.Name, source.Url, true, items.Count, null));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Источник RSS недоступен: {Source} ({Url})", source.Name, source.Url);
            return ([], new SourceFetchStatus(source.Name, source.Url, false, 0, ex.Message));
        }
    }

    private static string ClassifyCategory(string text, string fallbackCategory)
    {
        var tokens = TokenRegex
            .Matches(text.ToLowerInvariant())
            .Select(m => m.Value)
            .ToList();

        if (tokens.Count == 0)
            return fallbackCategory;

        var tokenSet = new HashSet<string>(tokens, StringComparer.Ordinal);
        var bestCategory = fallbackCategory;
        var bestHits = 0;

        foreach (var rule in CategoryRules)
        {
            var exactHits = rule.ExactWords.Count(w => tokenSet.Contains(w));
            var prefixHits = rule.Prefixes.Count(p => tokens.Any(t => t.StartsWith(p, StringComparison.Ordinal)));
            var hits = exactHits + prefixHits;

            if (hits > bestHits)
            {
                bestHits = hits;
                bestCategory = rule.Category;
            }
        }

        return bestCategory;
    }

    private static List<string> ExtractKeywords(string title, List<string> feedTags)
    {
        var tagTokens = feedTags
            .Select(t => t.Trim().ToLowerInvariant())
            .Where(t => t.Length is >= 3 and <= 24);

        var titleTokens = TokenRegex
            .Matches(title.ToLowerInvariant())
            .Select(m => m.Value)
            .Where(w => w.Length >= 4 && !StopWords.Contains(w));

        return tagTokens
            .Concat(titleTokens)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(8)
            .ToList();
    }

    private static string CleanText(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var decoded = WebUtility.HtmlDecode(input);
        var withoutHtml = HtmlTagRegex.Replace(decoded, " ");
        return WhitespaceRegex.Replace(withoutHtml, " ").Trim();
    }

    private static string Truncate(string value, int maxLength)
    {
        if (value.Length <= maxLength)
            return value;

        return value[..(maxLength - 1)].TrimEnd() + "…";
    }

    private static string ComputeArticleId(string url)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(url.Trim()));
        return Convert.ToHexString(hash)[..24].ToLowerInvariant();
    }
}