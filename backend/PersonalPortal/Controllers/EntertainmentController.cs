using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalPortal.Features.Entertainment.DrawTarot;
using PersonalPortal.Features.Entertainment.GetDailyEntertainment;
using PersonalPortal.Features.Entertainment.RollDice;

namespace PersonalPortal.Controllers;

[ApiController]
[Route("api/entertainment")]
public class EntertainmentController(ISender sender) : BaseController
{
    [HttpGet("daily")]
    public async Task<IActionResult> GetDaily([FromQuery] DateOnly? date, CancellationToken ct)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var result = await sender.Send(new GetDailyEntertainmentQuery(GetProfileKey(), targetDate), ct);
        return Ok(result);
    }

    [HttpPost("tarot/draw")]
    public async Task<IActionResult> DrawTarot([FromBody] DrawTarotRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new DrawTarotCommand(GetProfileKey(), request.Date), ct);
        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(new { tarot = result.Tarot, tarotDrawsRemaining = result.TarotDrawsRemaining });
    }

    [HttpPost("dice/roll")]
    public async Task<IActionResult> RollDice([FromBody] RollDiceRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new RollDiceCommand(GetProfileKey(), request.Date, request.Sides), ct);
        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }

        return Ok(new { roll = result.Roll, dice = result.Summary });
    }
}