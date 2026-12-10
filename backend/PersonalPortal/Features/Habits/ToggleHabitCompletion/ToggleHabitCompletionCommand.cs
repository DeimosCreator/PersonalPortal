using MediatR;

namespace PersonalPortal.Features.Habits.ToggleHabitCompletion;

public record ToggleHabitRequest(DateOnly Date);

public record ToggleHabitResult(
    bool IsSuccess,
    bool IsCompleted = false,
    DateOnly Date = default,
    string? ErrorMessage = null
);

public record ToggleHabitCompletionCommand(
    string ProfileKey,
    int HabitId,
    DateOnly Date
) : IRequest<ToggleHabitResult>;