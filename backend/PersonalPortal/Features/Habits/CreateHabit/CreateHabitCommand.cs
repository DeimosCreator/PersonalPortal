using MediatR;
using PersonalPortal.Features.Habits.Dtos;

namespace PersonalPortal.Features.Habits.CreateHabit;

public record CreateHabitRequest(string Title, string? Category, string? Color);

public record CreateHabitResult(bool IsSuccess, HabitItemResponse? Habit = null, string? ErrorMessage = null);

public record CreateHabitCommand(
    string ProfileKey,
    string Title,
    string? Category,
    string? Color
) : IRequest<CreateHabitResult>;