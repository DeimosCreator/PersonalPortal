using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalPortal.Features.Habits.CreateHabit;
using PersonalPortal.Features.Habits.DeleteHabit;
using PersonalPortal.Features.Habits.GetHabitCalendar;
using PersonalPortal.Features.Habits.GetHabitsForDate;
using PersonalPortal.Features.Habits.ToggleHabitCompletion;

namespace PersonalPortal.Controllers;

[ApiController]
[Route("api/habits")]
public class HabitsController(ISender sender) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetHabitsForDate([FromQuery] DateOnly? date, CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await sender.Send(new GetHabitsForDateQuery(GetProfileKey(), targetDate), ct);
        return Ok(result);
    }

    [HttpGet("calendar")]
    public async Task<IActionResult> GetCalendar([FromQuery] int? year, [FromQuery] int? month, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var targetYear = year ?? now.Year;
        var targetMonth = month ?? now.Month;

        if (targetMonth is < 1 or > 12 || targetYear is < 2000 or > 2100)
        {
            return BadRequest(new { message = "Некорректный год или месяц." });
        }

        var result = await sender.Send(new GetHabitCalendarQuery(GetProfileKey(), targetYear, targetMonth), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateHabit([FromBody] CreateHabitRequest request, CancellationToken ct)
    {
        var result = await sender.Send(
            new CreateHabitCommand(GetProfileKey(), request.Title, request.Category, request.Color),
            ct);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(result.Habit);
    }

    [HttpPost("{id:int}/toggle")]
    public async Task<IActionResult> ToggleCompletion(
        int id,
        [FromBody] ToggleHabitRequest request,
        CancellationToken ct)
    {
        var result = await sender.Send(
            new ToggleHabitCompletionCommand(GetProfileKey(), id, request.Date),
            ct);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(new { isCompleted = result.IsCompleted, date = result.Date });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHabit(int id, CancellationToken ct)
    {
        var deleted = await sender.Send(new DeleteHabitCommand(GetProfileKey(), id), ct);
        if (!deleted)
        {
            return NotFound(new { message = "Привычка не найдена." });
        }

        return NoContent();
    }
}