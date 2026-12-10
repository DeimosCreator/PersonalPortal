namespace PersonalPortal.Features.Habits.Dtos;

public record HabitItemResponse(
    int Id,
    string Title,
    string Category,
    string Color,
    bool IsCompletedOnSelectedDate,
    int CurrentStreak,
    int TotalCompletions,
    List<DateOnly> RecentCompletedDates
);

public record HabitHistoryEntryResponse(
    int HabitId,
    string HabitTitle,
    string Color,
    DateOnly CompletedDate,
    DateTime CompletedAt
);

public record HabitsForDateResponse(
    DateOnly SelectedDate,
    int CompletedCount,
    int TotalCount,
    List<HabitItemResponse> Habits,
    List<HabitHistoryEntryResponse> RecentHistory
);

public record CalendarDaySummaryResponse(
    DateOnly Date,
    int CompletedCount,
    int TotalCount,
    List<string> CompletedHabitTitles
);

public record HabitCalendarResponse(
    int Year,
    int Month,
    int TotalHabits,
    List<CalendarDaySummaryResponse> Days
);