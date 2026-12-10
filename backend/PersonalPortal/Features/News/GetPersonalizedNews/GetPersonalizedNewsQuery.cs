using MediatR;
using PersonalPortal.Features.News.Dtos;

namespace PersonalPortal.Features.News.GetPersonalizedNews;

public record GetPersonalizedNewsQuery(string ProfileKey, bool ForceRefresh = false) : IRequest<NewsFeedResponse>;