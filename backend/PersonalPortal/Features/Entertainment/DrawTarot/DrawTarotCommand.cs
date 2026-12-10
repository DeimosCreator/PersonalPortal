using MediatR;
using PersonalPortal.Features.Entertainment.Dtos;

namespace PersonalPortal.Features.Entertainment.DrawTarot;

public record DrawTarotRequest(DateOnly Date);

public record DrawTarotResult(
    bool IsSuccess,
    TarotDrawResponse? Tarot = null,
    int TarotDrawsRemaining = 0,
    string? ErrorMessage = null
);

public record DrawTarotCommand(string ProfileKey, DateOnly Date) : IRequest<DrawTarotResult>;