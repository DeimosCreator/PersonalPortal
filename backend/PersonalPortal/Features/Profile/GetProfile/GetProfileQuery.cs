using MediatR;
using PersonalPortal.Features.Profile.Dtos;

namespace PersonalPortal.Features.Profile.GetProfile;

public record GetProfileQuery(string ProfileKey) : IRequest<ProfileResponse>;