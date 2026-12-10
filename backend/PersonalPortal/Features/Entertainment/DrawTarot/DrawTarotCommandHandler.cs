using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.Entertainment.Dtos;
using PersonalPortal.Features.Entertainment.GetDailyEntertainment;
using PersonalPortal.Models.Entities;
using PersonalPortal.Services;

namespace PersonalPortal.Features.Entertainment.DrawTarot;

public class DrawTarotCommandHandler(
    AppDbContext db,
    IDailyContentService dailyContentService)
    : IRequestHandler<DrawTarotCommand, DrawTarotResult>
{
    public async Task<DrawTarotResult> Handle(DrawTarotCommand request, CancellationToken cancellationToken)
    {
        var existing = await db.DailyTarotDraws
            .FirstOrDefaultAsync(t => t.ProfileKey == request.ProfileKey && t.Date == request.Date, cancellationToken);

        if (existing != null && existing.DrawCount >= GetDailyEntertainmentQueryHandler.MaxTarotDrawsPerDay)
        {
            return new DrawTarotResult(
                false,
                ErrorMessage: "Лимит раскладов на этот день исчерпан (2 из 2: карта дня и 1 уточнение). Выберите другой день.");
        }

        var card = dailyContentService.DrawRandomTarotCard(existing?.CardId);
        var isReversed = Random.Shared.Next(100) < 30; // 30% шанс перевёрнутой карты
        var meaning = isReversed ? card.ReversedMeaning : card.UprightMeaning;

        if (existing == null)
        {
            existing = new DailyTarotDraw
            {
                ProfileKey = request.ProfileKey,
                Date = request.Date,
                CardId = card.Id,
                ArcanaNumber = card.ArcanaNumber,
                CardName = card.Name,
                IsReversed = isReversed,
                Meaning = meaning,
                Advice = card.Advice,
                DrawCount = 1,
                DrawnAt = DateTime.UtcNow
            };
            db.DailyTarotDraws.Add(existing);
        }
        else
        {
            existing.CardId = card.Id;
            existing.ArcanaNumber = card.ArcanaNumber;
            existing.CardName = card.Name;
            existing.IsReversed = isReversed;
            existing.Meaning = meaning;
            existing.Advice = card.Advice;
            existing.DrawCount += 1;
            existing.DrawnAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);

        var response = new TarotDrawResponse(
            existing.CardId,
            existing.ArcanaNumber,
            existing.CardName,
            existing.IsReversed,
            existing.Meaning,
            existing.Advice,
            existing.DrawCount,
            existing.DrawnAt);

        return new DrawTarotResult(
            true,
            Tarot: response,
            TarotDrawsRemaining: Math.Max(0, GetDailyEntertainmentQueryHandler.MaxTarotDrawsPerDay - existing.DrawCount));
    }
}