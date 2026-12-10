using MediatR;
using PersonalPortal.Features.Habits.Dtos;

namespace PersonalPortal.Features.Habits.GetHabitsForDate;

public record GetHabitsForDateQuery(string ProfileKey, DateOnly SelectedDate) : IRequest<HabitsForDateResponse>;