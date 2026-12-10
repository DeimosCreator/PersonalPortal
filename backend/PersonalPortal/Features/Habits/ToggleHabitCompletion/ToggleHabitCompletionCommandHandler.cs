using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Models.Entities;

namespace PersonalPortal.Features.Habits.ToggleHabitCompletion;

public class ToggleHabitCompletionCommandHandler(AppDbContext db)
    : IRequestHandler<ToggleHabitCompletionCommand, ToggleHabitResult>
{
    public async Task<ToggleHabitResult> Handle(
        ToggleHabitCompletionCommand request,
        CancellationToken cancellationToken)
    {
        var maxAllowedDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
        if (request.Date > maxAllowedDate)
        {
            return new ToggleHabitResult(false, ErrorMessage: "Нельзя отметить выполнение привычки для будущей даты.");
        }

        var habitExists = await db.Habits
            .AnyAsync(h => h.Id == request.HabitId && h.ProfileKey == request.ProfileKey, cancellationToken);

        if (!habitExists)
        {
            return new ToggleHabitResult(false, ErrorMessage: "Привычка не найдена.");
        }

        var existing = await db.HabitCompletions
            .FirstOrDefaultAsync(
                c => c.HabitId == request.HabitId && c.CompletedDate == request.Date,
                cancellationToken);

        if (existing != null)
        {
            db.HabitCompletions.Remove(existing);
            await db.SaveChangesAsync(cancellationToken);
            return new ToggleHabitResult(true, IsCompleted: false, Date: request.Date);
        }

        db.HabitCompletions.Add(new HabitCompletion
        {
            HabitId = request.HabitId,
            CompletedDate = request.Date,
            CompletedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(cancellationToken);
        return new ToggleHabitResult(true, IsCompleted: true, Date: request.Date);
    }
}