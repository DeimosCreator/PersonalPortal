using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.Profile.GetProfile;
using PersonalPortal.Models.Entities;
using PersonalPortal.Services;

namespace PersonalPortal.Features.Profile.UpdateProfile;

public class UpdateProfileCommandHandler(
    AppDbContext db,
    IZodiacService zodiacService) : IRequestHandler<UpdateProfileCommand, UpdateProfileResult>
{
    public async Task<UpdateProfileResult> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var validationError = zodiacService.ValidateBirthDate(request.BirthDate, today);
        if (validationError != null)
        {
            return new UpdateProfileResult(false, ErrorMessage: validationError);
        }

        var normalizedName = string.IsNullOrWhiteSpace(request.DisplayName)
            ? "Пользователь"
            : request.DisplayName.Trim();

        var normalizedInterests = request.Interests
            .Where(i => !string.IsNullOrWhiteSpace(i))
            .Select(i => i.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(12)
            .ToList();

        var profile = await db.UserProfiles
            .FirstOrDefaultAsync(p => p.ProfileKey == request.ProfileKey, cancellationToken);

        if (profile == null)
        {
            profile = new UserProfile
            {
                ProfileKey = request.ProfileKey,
                CreatedAt = DateTime.UtcNow
            };
            db.UserProfiles.Add(profile);
        }

        profile.DisplayName = normalizedName;
        profile.BirthDate = request.BirthDate;
        profile.Interests = normalizedInterests;
        profile.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return new UpdateProfileResult(
            true,
            Profile: GetProfileQueryHandler.MapToResponse(profile, zodiacService)
        );
    }
}