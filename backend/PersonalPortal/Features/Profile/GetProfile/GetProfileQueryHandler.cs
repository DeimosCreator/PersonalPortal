using MediatR;
using Microsoft.EntityFrameworkCore;
using PersonalPortal.Data;
using PersonalPortal.Features.Profile.Dtos;
using PersonalPortal.Models.Entities;
using PersonalPortal.Services;

namespace PersonalPortal.Features.Profile.GetProfile;

public class GetProfileQueryHandler(
    AppDbContext db,
    IZodiacService zodiacService) : IRequestHandler<GetProfileQuery, ProfileResponse>
{
    public async Task<ProfileResponse> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .FirstOrDefaultAsync(p => p.ProfileKey == request.ProfileKey, cancellationToken);

        if (profile != null) return MapToResponse(profile, zodiacService);
        profile = new UserProfile
        {
            ProfileKey = request.ProfileKey,
            DisplayName = "Гость",
            Interests = []
        };
        db.UserProfiles.Add(profile);
        await db.SaveChangesAsync(cancellationToken);

        return MapToResponse(profile, zodiacService);
    }

    internal static ProfileResponse MapToResponse(UserProfile profile, IZodiacService zodiacService)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        int? age = null;
        ZodiacInfo? zodiac = null;

        if (!profile.BirthDate.HasValue)
            return new ProfileResponse(
                ProfileKey: profile.ProfileKey,
                DisplayName: profile.DisplayName,
                BirthDate: profile.BirthDate,
                Age: age,
                ZodiacSign: zodiac?.Sign.ToString(),
                ZodiacName: zodiac?.NameRu,
                ZodiacSymbol: zodiac?.Symbol,
                ZodiacElement: zodiac?.Element,
                Interests: profile.Interests,
                AvailableInterests: InterestCatalog.DefaultInterests,
                IsConfigured: profile.BirthDate.HasValue
            );
        age = zodiacService.CalculateAge(profile.BirthDate.Value, today);
        zodiac = zodiacService.GetZodiacInfo(profile.BirthDate.Value);

        return new ProfileResponse(
            ProfileKey: profile.ProfileKey,
            DisplayName: profile.DisplayName,
            BirthDate: profile.BirthDate,
            Age: age,
            ZodiacSign: zodiac?.Sign.ToString(),
            ZodiacName: zodiac?.NameRu,
            ZodiacSymbol: zodiac?.Symbol,
            ZodiacElement: zodiac?.Element,
            Interests: profile.Interests,
            AvailableInterests: InterestCatalog.DefaultInterests,
            IsConfigured: profile.BirthDate.HasValue
        );
    }
}