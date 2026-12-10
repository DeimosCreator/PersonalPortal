using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.Habits.Dtos;

namespace PersonalPortal.Features.Habits.GetHabitCalendar;

public class GetHabitCalendarQueryHandler(AppDbContext db)
    : IRequestHandler<GetHabitCalendarQuery, HabitCalendarResponse>
{
    public async Task<HabitCalendarResponse> Handle(
        GetHabitCalendarQuery request,
        CancellationToken cancellationToken)
    {
        var firstDay = new DateOnly(request.Year, request.Month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);

        var habits = await db.Habits
            .AsNoTracking()
            .Where(h => h.ProfileKey == request.ProfileKey)
            .Select(h => new { h.Id, h.Title })
            .ToListAsync(cancellationToken);

        var habitIds = habits.Select(h => h.Id).ToList();
        var titleById = habits.ToDictionary(h => h.Id, h => h.Title);

        var completions = habitIds.Count == 0
            ? []
            : await db.HabitCompletions
                .AsNoTracking()
                .Where(c => habitIds.Contains(c.HabitId)
                            && c.CompletedDate >= firstDay
                            && c.CompletedDate <= lastDay)
                .ToListAsync(cancellationToken);

        var days = completions
            .GroupBy(c => c.CompletedDate)
            .OrderBy(g => g.Key)
            .Select(g => new CalendarDaySummaryResponse(
                Date: g.Key,
                CompletedCount: g.Count(),
                TotalCount: habits.Count,
                CompletedHabitTitles: g
                    .Select(c => titleById.GetValueOrDefault(c.HabitId, string.Empty))
                    .Where(t => !string.IsNullOrEmpty(t))
                    .ToList()))
            .ToList();

        return new HabitCalendarResponse(
            Year: request.Year,
            Month: request.Month,
            TotalHabits: habits.Count,
            Days: days
        );
    }
}