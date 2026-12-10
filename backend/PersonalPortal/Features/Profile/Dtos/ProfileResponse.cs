namespace PersonalPortal.Features.Profile.Dtos;

public record ProfileResponse(
    string ProfileKey,
    string DisplayName,
    DateOnly? BirthDate,
    int? Age,
    string? ZodiacSign,
    string? ZodiacName,
    string? ZodiacSymbol,
    string? ZodiacElement,
    List<string> Interests,
    IReadOnlyList<string> AvailableInterests,
    bool IsConfigured
);