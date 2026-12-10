using PersonalPortal.Models.Enums;

namespace PersonalPortal.Services;

public record ZodiacInfo(ZodiacSign Sign, string NameRu, string Symbol, string Element);

public interface IZodiacService
{
    string? ValidateBirthDate(DateOnly birthDate, DateOnly today);
    int CalculateAge(DateOnly birthDate, DateOnly today);
    ZodiacInfo GetZodiacInfo(DateOnly birthDate);
}

public class ZodiacService : IZodiacService
{
    public string? ValidateBirthDate(DateOnly birthDate, DateOnly today)
    {
        if (birthDate > today)
            return "Дата рождения не может быть в будущем.";

        var age = CalculateAge(birthDate, today);
        if (age > 120)
            return "Проверьте дату рождения: возраст не может превышать 120 лет.";

        return null;
    }

    public int CalculateAge(DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        if (birthDate > today.AddYears(-age))
            age--;

        return Math.Max(0, age);
    }

    public ZodiacInfo GetZodiacInfo(DateOnly birthDate)
    {
        var sign = (birthDate.Month, birthDate.Day) switch
        {
            (1, <= 19) => ZodiacSign.Capricorn,
            (1, >= 20) => ZodiacSign.Aquarius,
            (2, <= 18) => ZodiacSign.Aquarius,
            (2, >= 19) => ZodiacSign.Pisces,
            (3, <= 20) => ZodiacSign.Pisces,
            (3, >= 21) => ZodiacSign.Aries,
            (4, <= 19) => ZodiacSign.Aries,
            (4, >= 20) => ZodiacSign.Taurus,
            (5, <= 20) => ZodiacSign.Taurus,
            (5, >= 21) => ZodiacSign.Gemini,
            (6, <= 20) => ZodiacSign.Gemini,
            (6, >= 21) => ZodiacSign.Cancer,
            (7, <= 22) => ZodiacSign.Cancer,
            (7, >= 23) => ZodiacSign.Leo,
            (8, <= 22) => ZodiacSign.Leo,
            (8, >= 23) => ZodiacSign.Virgo,
            (9, <= 22) => ZodiacSign.Virgo,
            (9, >= 23) => ZodiacSign.Libra,
            (10, <= 22) => ZodiacSign.Libra,
            (10, >= 23) => ZodiacSign.Scorpio,
            (11, <= 21) => ZodiacSign.Scorpio,
            (11, >= 22) => ZodiacSign.Sagittarius,
            (12, <= 21) => ZodiacSign.Sagittarius,
            _ => ZodiacSign.Capricorn
        };

        return sign switch
        {
            ZodiacSign.Capricorn => new ZodiacInfo(sign, "Козерог", "♑", "Земля"),
            ZodiacSign.Aquarius => new ZodiacInfo(sign, "Водолей", "♒", "Воздух"),
            ZodiacSign.Pisces => new ZodiacInfo(sign, "Рыбы", "♓", "Вода"),
            ZodiacSign.Aries => new ZodiacInfo(sign, "Овен", "♈", "Огонь"),
            ZodiacSign.Taurus => new ZodiacInfo(sign, "Телец", "♉", "Земля"),
            ZodiacSign.Gemini => new ZodiacInfo(sign, "Близнецы", "♊", "Воздух"),
            ZodiacSign.Cancer => new ZodiacInfo(sign, "Рак", "♋", "Вода"),
            ZodiacSign.Leo => new ZodiacInfo(sign, "Лев", "♌", "Огонь"),
            ZodiacSign.Virgo => new ZodiacInfo(sign, "Дева", "♍", "Земля"),
            ZodiacSign.Libra => new ZodiacInfo(sign, "Весы", "♎", "Воздух"),
            ZodiacSign.Scorpio => new ZodiacInfo(sign, "Скорпион", "♏", "Вода"),
            ZodiacSign.Sagittarius => new ZodiacInfo(sign, "Стрелец", "♐", "Огонь"),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}