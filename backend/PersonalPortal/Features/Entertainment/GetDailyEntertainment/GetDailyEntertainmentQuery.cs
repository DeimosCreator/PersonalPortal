using MediatR;
using PersonalPortal.Features.Entertainment.Dtos;

namespace PersonalPortal.Features.Entertainment.GetDailyEntertainment;

public record GetDailyEntertainmentQuery(string ProfileKey, DateOnly Date) : IRequest<DailyEntertainmentResponse>;