using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.Entertainment.Dtos;
using PersonalPortal.Services;

namespace PersonalPortal.Features.Entertainment.GetDailyEntertainment;

public class GetDailyEntertainmentQueryHandler(
    AppDbContext db,
    IZodiacService zodiacService,
    IDailyContentService dailyContentService)
    : IRequestHandler<GetDailyEntertainmentQuery, DailyEntertainmentResponse>
{
    public const int MaxTarotDrawsPerDay = 2;
    public const int MaxDiceRollsPerDay = 10;

    public async Task<DailyEntertainmentResponse> Handle(
        GetDailyEntertainmentQuery request,
        CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProfileKey == request.ProfileKey, cancellationToken);

        ZodiacInfo? zodiac = profile?.BirthDate is not null
            ? zodiacService.GetZodiacInfo(profile.BirthDate.Value)
            : null;

        var guidance = dailyContentService.GetDailyGuidance(request.Date, zodiac?.Sign);

        var tarot = await db.DailyTarotDraws
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ProfileKey == request.ProfileKey && t.Date == request.Date, cancellationToken);

        var tarotDto = tarot == null
            ? null
            : new TarotDrawResponse(
                tarot.CardId,
                tarot.ArcanaNumber,
                tarot.CardName,
                tarot.IsReversed,
                tarot.Meaning,
                tarot.Advice,
                tarot.DrawCount,
                tarot.DrawnAt);

        var diceLogs = await db.DiceRollLogs
            .AsNoTracking()
            .Where(d => d.ProfileKey == request.ProfileKey && d.Date == request.Date)
            .OrderByDescending(d => d.RolledAt)
            .ToListAsync(cancellationToken);

        var diceHistory = diceLogs
            .Select(d => new DiceRollResponse(d.Id, d.Sides, d.Value, d.Interpretation, d.RolledAt))
            .ToList();

        var drawsUsed = tarot?.DrawCount ?? 0;

        return new DailyEntertainmentResponse(
            Date: request.Date,
            IsEntertainment: true,
            Disclaimer: dailyContentService.Disclaimer,
            HasBirthDate: zodiac != null,
            ZodiacName: zodiac?.NameRu,
            ZodiacSymbol: zodiac?.Symbol,
            Affirmation: guidance.Affirmation,
            FocusTag: guidance.FocusTag,
            HoroscopeText: guidance.HoroscopeText,
            LuckyNumber: guidance.LuckyNumber,
            Tarot: tarotDto,
            TarotDrawsRemaining: Math.Max(0, MaxTarotDrawsPerDay - drawsUsed),
            MaxTarotDrawsPerDay: MaxTarotDrawsPerDay,
            TarotRuleDescription: "Правило: 1 основная карта дня + 1 повторный выбор (уточнение) для выбранной даты.",
            Dice: new DiceSummaryResponse(
                RollCount: diceHistory.Count,
                MaxRollsPerDay: MaxDiceRollsPerDay,
                LastRoll: diceHistory.FirstOrDefault(),
                History: diceHistory),
            DiceRuleDescription: "Правило: до 10 бросков в день с сохранением истории выбранной даты."
        );
    }
}