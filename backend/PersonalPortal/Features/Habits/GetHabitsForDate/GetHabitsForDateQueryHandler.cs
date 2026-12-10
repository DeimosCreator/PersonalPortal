using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.Habits.Dtos;

namespace PersonalPortal.Features.Habits.GetHabitsForDate;

public class GetHabitsForDateQueryHandler(AppDbContext db)
    : IRequestHandler<GetHabitsForDateQuery, HabitsForDateResponse>
{
    public async Task<HabitsForDateResponse> Handle(
        GetHabitsForDateQuery request,
        CancellationToken cancellationToken)
    {
        var habits = await db.Habits
            .AsNoTracking()
            .Where(h => h.ProfileKey == request.ProfileKey)
            .Include(h => h.Completions)
            .OrderBy(h => h.CreatedAt)
            .ToListAsync(cancellationToken);

        var recentCutoff = request.SelectedDate.AddDays(-13);

        var habitItems = habits.Select(habit =>
        {
            var dateSet = habit.Completions
                .Select(c => c.CompletedDate)
                .ToHashSet();

            var isCompletedOnDate = dateSet.Contains(request.SelectedDate);
            var streak = CalculateStreak(dateSet, request.SelectedDate);
            var recentDates = dateSet
                .Where(d => d >= recentCutoff && d <= request.SelectedDate)
                .OrderBy(d => d)
                .ToList();

            return new HabitItemResponse(
                habit.Id,
                habit.Title,
                habit.Category,
                habit.Color,
                isCompletedOnDate,
                streak,
                dateSet.Count,
                recentDates
            );
        }).ToList();

        var recentHistory = habits
            .SelectMany(h => h.Completions.Select(c => new HabitHistoryEntryResponse(
                h.Id,
                h.Title,
                h.Color,
                c.CompletedDate,
                c.CompletedAt)))
            .OrderByDescending(x => x.CompletedDate)
            .ThenByDescending(x => x.CompletedAt)
            .Take(20)
            .ToList();

        return new HabitsForDateResponse(
            SelectedDate: request.SelectedDate,
            CompletedCount: habitItems.Count(h => h.IsCompletedOnSelectedDate),
            TotalCount: habitItems.Count,
            Habits: habitItems,
            RecentHistory: recentHistory
        );
    }

    private static int CalculateStreak(HashSet<DateOnly> completedDates, DateOnly referenceDate)
    {
        if (completedDates.Count == 0)
            return 0;

        var cursor = completedDates.Contains(referenceDate)
            ? referenceDate
            : completedDates.Contains(referenceDate.AddDays(-1))
                ? referenceDate.AddDays(-1)
                : (DateOnly?)null;

        if (cursor == null)
            return 0;

        var streak = 0;
        var current = cursor.Value;
        while (completedDates.Contains(current))
        {
            streak++;
            current = current.AddDays(-1);
        }

        return streak;
    }
}