using MediatR;
using PersonalPortal.Features.Habits.Dtos;

namespace PersonalPortal.Features.Habits.GetHabitCalendar;

public record GetHabitCalendarQuery(string ProfileKey, int Year, int Month) : IRequest<HabitCalendarResponse>;