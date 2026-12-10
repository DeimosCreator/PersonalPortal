using MediatR;

namespace PersonalPortal.Features.Habits.DeleteHabit;

public record DeleteHabitCommand(string ProfileKey, int HabitId) : IRequest<bool>;