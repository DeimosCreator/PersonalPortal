namespace PersonalPortal.Features.Entertainment.Dtos;

public record TarotDrawResponse(
    string CardId,
    string ArcanaNumber,
    string CardName,
    bool IsReversed,
    string Meaning,
    string Advice,
    int DrawCount,
    DateTime DrawnAt
);

public record DiceRollResponse(
    int Id,
    int Sides,
    int Value,
    string Interpretation,
    DateTime RolledAt
);

public record DiceSummaryResponse(
    int RollCount,
    int MaxRollsPerDay,
    DiceRollResponse? LastRoll,
    List<DiceRollResponse> History
);

public record DailyEntertainmentResponse(
    DateOnly Date,
    bool IsEntertainment,
    string Disclaimer,
    bool HasBirthDate,
    string? ZodiacName,
    string? ZodiacSymbol,
    string Affirmation,
    string FocusTag,
    string HoroscopeText,
    int LuckyNumber,
    TarotDrawResponse? Tarot,
    int TarotDrawsRemaining,
    int MaxTarotDrawsPerDay,
    string TarotRuleDescription,
    DiceSummaryResponse Dice,
    string DiceRuleDescription
);