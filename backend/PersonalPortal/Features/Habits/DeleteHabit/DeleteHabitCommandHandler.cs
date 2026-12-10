using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;

namespace PersonalPortal.Features.Habits.DeleteHabit;

public class DeleteHabitCommandHandler(AppDbContext db) : IRequestHandler<DeleteHabitCommand, bool>
{
    public async Task<bool> Handle(DeleteHabitCommand request, CancellationToken cancellationToken)
    {
        var habit = await db.Habits
            .FirstOrDefaultAsync(h => h.Id == request.HabitId && h.ProfileKey == request.ProfileKey, cancellationToken);

        if (habit == null)
            return false;

        db.Habits.Remove(habit);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}