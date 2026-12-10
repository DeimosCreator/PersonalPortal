using MediatR;
using PersonalPortal.Features.Entertainment.Dtos;

namespace PersonalPortal.Features.Entertainment.RollDice;

public record RollDiceRequest(DateOnly Date, int Sides = 6);

public record RollDiceResult(
    bool IsSuccess,
    DiceRollResponse? Roll = null,
    DiceSummaryResponse? Summary = null,
    string? ErrorMessage = null
);

public record RollDiceCommand(string ProfileKey, DateOnly Date, int Sides) : IRequest<RollDiceResult>;