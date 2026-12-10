using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.Entertainment.Dtos;
using PersonalPortal.Features.Entertainment.GetDailyEntertainment;
using PersonalPortal.Models.Entities;
using PersonalPortal.Services;

namespace PersonalPortal.Features.Entertainment.RollDice;

public class RollDiceCommandHandler(
    AppDbContext db,
    IDailyContentService dailyContentService)
    : IRequestHandler<RollDiceCommand, RollDiceResult>
{
    private static readonly int[] AllowedSides = [4, 6, 8, 10, 12, 20];

    public async Task<RollDiceResult> Handle(RollDiceCommand request, CancellationToken cancellationToken)
    {
        if (!AllowedSides.Contains(request.Sides))
        {
            return new RollDiceResult(false, ErrorMessage: "Поддерживаются кубики с гранями: 4, 6, 8, 10, 12, 20.");
        }

        var existingLogs = await db.DiceRollLogs
            .Where(d => d.ProfileKey == request.ProfileKey && d.Date == request.Date)
            .OrderByDescending(d => d.RolledAt)
            .ToListAsync(cancellationToken);

        if (existingLogs.Count >= GetDailyEntertainmentQueryHandler.MaxDiceRollsPerDay)
        {
            return new RollDiceResult(
                false,
                ErrorMessage: $"Достигнут лимит в {GetDailyEntertainmentQueryHandler.MaxDiceRollsPerDay} бросков для выбранного дня.");
        }

        var value = Random.Shared.Next(1, request.Sides + 1);
        var interpretation = dailyContentService.InterpretDiceRoll(value, request.Sides);

        var roll = new DiceRollLog
        {
            ProfileKey = request.ProfileKey,
            Date = request.Date,
            Sides = request.Sides,
            Value = value,
            Interpretation = interpretation,
            RolledAt = DateTime.UtcNow
        };

        db.DiceRollLogs.Add(roll);
        await db.SaveChangesAsync(cancellationToken);

        var rollDto = new DiceRollResponse(roll.Id, roll.Sides, roll.Value, roll.Interpretation, roll.RolledAt);
        var history = new List<DiceRollResponse> { rollDto };
        history.AddRange(existingLogs.Select(d =>
            new DiceRollResponse(d.Id, d.Sides, d.Value, d.Interpretation, d.RolledAt)));

        var summary = new DiceSummaryResponse(
            RollCount: history.Count,
            MaxRollsPerDay: GetDailyEntertainmentQueryHandler.MaxDiceRollsPerDay,
            LastRoll: rollDto,
            History: history);

        return new RollDiceResult(true, Roll: rollDto, Summary: summary);
    }
}