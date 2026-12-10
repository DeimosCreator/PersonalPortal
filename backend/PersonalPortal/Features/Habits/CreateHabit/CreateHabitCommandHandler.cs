using MediatR;
using PersonalPortal.Data;
using PersonalPortal.Features.Habits.Dtos;
using PersonalPortal.Models.Entities;

namespace PersonalPortal.Features.Habits.CreateHabit;

public class CreateHabitCommandHandler(AppDbContext db)
    : IRequestHandler<CreateHabitCommand, CreateHabitResult>
{
    public async Task<CreateHabitResult> Handle(
        CreateHabitCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return new CreateHabitResult(false, ErrorMessage: "Введите название привычки.");
        }

        var habit = new Habit
        {
            ProfileKey = request.ProfileKey,
            Title = request.Title.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "Общее" : request.Category.Trim(),
            Color = string.IsNullOrWhiteSpace(request.Color) ? "#10B981" : request.Color.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        db.Habits.Add(habit);
        await db.SaveChangesAsync(cancellationToken);

        var response = new HabitItemResponse(
            habit.Id,
            habit.Title,
            habit.Category,
            habit.Color,
            IsCompletedOnSelectedDate: false,
            CurrentStreak: 0,
            TotalCompletions: 0,
            RecentCompletedDates: []
        );

        return new CreateHabitResult(true, Habit: response);
    }
}