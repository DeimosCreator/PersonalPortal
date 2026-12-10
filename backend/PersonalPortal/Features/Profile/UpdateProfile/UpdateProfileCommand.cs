using MediatR;
using PersonalPortal.Features.Profile.Dtos;

namespace PersonalPortal.Features.Profile.UpdateProfile;

public record UpdateProfileRequest(
    string DisplayName,
    DateOnly BirthDate,
    List<string> Interests
);

public record UpdateProfileResult(
    bool IsSuccess,
    ProfileResponse? Profile = null,
    string? ErrorMessage = null
);

public record UpdateProfileCommand(
    string ProfileKey,
    string DisplayName,
    DateOnly BirthDate,
    List<string> Interests
) : IRequest<UpdateProfileResult>;