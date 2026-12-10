using System.Security.Cryptography;
using System.Text;
using PersonalPortal.Models.Enums;

namespace PersonalPortal.Services;

public record TarotCardDefinition(
    string Id,
    string ArcanaNumber,
    string Name,
    string UprightMeaning,
    string ReversedMeaning,
    string Advice
);

public record DailyGuidance(
    string Affirmation,
    string FocusTag,
    string HoroscopeText,
    int LuckyNumber
);

public interface IDailyContentService
{
    string Disclaimer { get; }
    DailyGuidance GetDailyGuidance(DateOnly date, ZodiacSign? zodiacSign);
    TarotCardDefinition DrawRandomTarotCard(string? excludeCardId = null);
    string InterpretDiceRoll(int value, int sides);
}

public class DailyContentService : IDailyContentService
{
    public string Disclaimer =>
        "Развлекательный контент: гороскоп, установка дня, Таро и кубик предназначены для вдохновения и не являются научным прогнозом.";

    private static readonly (string Text, string Focus)[] Affirmations =
    [
        ("Маленький шаг сегодня важнее идеального плана на завтра.", "Прогресс"),
        ("Я фокусируюсь на том, что могу контролировать прямо сейчас.", "Осознанность"),
        ("Сложные задачи легче решаются, если разбить их на блоки по 20 минут.", "Фокус"),
        ("Сегодня хороший день, чтобы завершить одно давно отложенное дело.", "Завершение"),
        ("Спокойный ритм даёт больше результата, чем постоянная спешка.", "Баланс"),
        ("Любопытство открывает возможности там, где другие видят рутину.", "Интерес"),
        ("Каждая выполненная привычка — это голос за ту версию себя, которой я хочу стать.", "Дисциплина"),
        ("Я позволяю себе делать паузы, чтобы сохранять ясность ума.", "Восстановление"),
        ("Случайные идеи сегодня могут стать отличным проектом завтра.", "Творчество"),
        ("Порядок в мелочах освобождает энергию для главного.", "Структура")
    ];

    private static readonly string[] HoroscopeOpenings =
    [
        "День благоприятен для вдумчивой работы и наведения порядка в текущих планах.",
        "Энергия дня подталкивает к свежим идеям и смене привычного ракурса.",
        "Удачный момент для спокойных переговоров, чтения и обучения новому.",
        "Стоит прислушаться к интуиции, но ключевые решения лучше проверять фактами.",
        "Хороший темп для закрытия рутинных задач и укрепления полезных привычек.",
        "День может принести неожиданную новость или интересную точку зрения."
    ];

    private static readonly string[] HoroscopeTips =
    [
        "Во второй половине дня оставьте время на отдых без экранов.",
        "Не перегружайте список дел: выберите 2–3 приоритета и доведите их до конца.",
        "Разговор с близким человеком или коллегой даст полезную подсказку.",
        "Обратите внимание на детали — именно там сегодня скрыта главная выгода.",
        "Позвольте себе немного спонтанности: небольшая прогулка обновит фокус.",
        "Вечером полезно зафиксировать итоги дня, чтобы снизить фоновый шум."
    ];

    private static readonly TarotCardDefinition[] TarotDeck =
    [
        new("fool", "0", "Шут",
            "Открытость новому опыту, свежий старт и готовность попробовать непривычный путь.",
            "Поспешность и риск упустить важные детали перед стартом.",
            "Сделайте пробный шаг без страха ошибиться, но проверьте базовые факты."),
        new("magician", "I", "Маг",
            "У вас уже есть все нужные инструменты и навыки для реализации задуманного.",
            "Распыление внимания на слишком много задач сразу.",
            "Соберите ресурсы в одну точку и начните действовать."),
        new("priestess", "II", "Верховная Жрица",
            "Время тихого анализа, наблюдения и доверия внутреннему чутью.",
            "Скрытая информация или нежелание замечать очевидные сигналы.",
            "Не торопитесь с выводами — дайте ситуации раскрыться."),
        new("empress", "III", "Императрица",
            "Творческий рост, забота о себе, уют и плодотворное развитие идей.",
            "Усталость из-за попытки контролировать всё вокруг.",
            "Добавьте в день комфорт, движение и заботу о своём теле."),
        new("emperor", "IV", "Император",
            "Структура, дисциплина, твёрдые границы и опора на здравый смысл.",
            "Излишняя жёсткость там, где нужна гибкость.",
            "Наведите порядок в расписании и опирайтесь на чёткие правила."),
        new("chariot", "VII", "Колесница",
            "Уверенное движение вперёд, прорыв и управление сложным процессом.",
            "Потеря курса или движение на автопилоте.",
            "Держите руль крепко и сверяйтесь с главной целью дня."),
        new("hermit", "IX", "Отшельник",
            "Полезное уединение, глубокий фокус и поиск собственных ответов.",
            "Чрезмерная замкнутость или откладывание общения.",
            "Выделите хотя бы 30 минут в тишине для важных мыслей."),
        new("wheel", "X", "Колесо Фортуны",
            "Неожиданный поворот событий, удачное стечение обстоятельств и перемены.",
            "Сопротивление изменениям, которые уже назрели.",
            "Будьте готовы быстро адаптироваться к новым вводным."),
        new("strength", "VIII", "Сила",
            "Мягкая выдержка, спокойная уверенность и преодоление сомнений.",
            "Внутренняя усталость или нетерпеливость.",
            "Действуйте спокойно и последовательно — мягкость сейчас сильнее напора."),
        new("star", "XVII", "Звезда",
            "Вдохновение, ясность перспективы, надежда и восстановление сил.",
            "Сомнения в своих силах и потеря интереса.",
            "Вспомните, ради чего вы начали, и позвольте себе вдохновиться."),
        new("sun", "XIX", "Солнце",
            "Ясность, радость, заметный успех и прилив жизненной энергии.",
            "Мелкие задержки на пути к хорошему результату.",
            "Делитесь теплом и отмечайте даже небольшие победы."),
        new("world", "XXI", "Мир",
            "Гармоничное завершение этапа, целостность и готовность к новому циклу.",
            "Незакрытый мелкий хвост, который мешает двигаться дальше.",
            "Доведите начатое до красивой точки и отпразднуйте прогресс.")
    ];

    public DailyGuidance GetDailyGuidance(DateOnly date, ZodiacSign? zodiacSign)
    {
        var signKey = zodiacSign?.ToString() ?? "Generic";
        var baseSeed = $"{date:yyyy-MM-dd}:{signKey}";

        var affIndex = StableIndex($"{baseSeed}:aff", Affirmations.Length);
        var (affirmation, focusTag) = Affirmations[affIndex];

        var openIndex = StableIndex($"{baseSeed}:open", HoroscopeOpenings.Length);
        var tipIndex = StableIndex($"{baseSeed}:tip", HoroscopeTips.Length);
        var luckyNumber = StableIndex($"{baseSeed}:num", 99) + 1;

        var elementTone = zodiacSign switch
        {
            ZodiacSign.Aries or ZodiacSign.Leo or ZodiacSign.Sagittarius
                => "Огненная динамика дня: направьте энергию в одно конкретное дело.",
            ZodiacSign.Taurus or ZodiacSign.Virgo or ZodiacSign.Capricorn
                => "Земной практичный настрой: лучше всего сработают чёткие шаги и расчёт.",
            ZodiacSign.Gemini or ZodiacSign.Libra or ZodiacSign.Aquarius
                => "Воздушная лёгкость: ищите свежие идеи через чтение, диалог и обмен мыслями.",
            ZodiacSign.Cancer or ZodiacSign.Scorpio or ZodiacSign.Pisces
                => "Водная глубина: берегите эмоциональный ресурс и слушайте свой темп.",
            _ => "Укажите дату рождения в профиле, чтобы гороскоп учитывал ваш знак зодиака."
        };

        var horoscope = $"{elementTone} {HoroscopeOpenings[openIndex]} {HoroscopeTips[tipIndex]}";

        return new DailyGuidance(affirmation, focusTag, horoscope, luckyNumber);
    }

    public TarotCardDefinition DrawRandomTarotCard(string? excludeCardId = null)
    {
        var pool = string.IsNullOrWhiteSpace(excludeCardId)
            ? TarotDeck
            : TarotDeck.Where(c => c.Id != excludeCardId).ToArray();

        return pool[Random.Shared.Next(pool.Length)];
    }

    public string InterpretDiceRoll(int value, int sides)
    {
        var ratio = (double)value / sides;
        return ratio switch
        {
            >= 0.85 => "Высокий бросок! Отличный знак рискнуть и взяться за смелую задачу.",
            >= 0.55 => "Уверенный результат — день пройдёт ровно и продуктивно.",
            >= 0.30 => "Спокойный баланс: двигайтесь без спешки и перепроверяйте детали.",
            _ => "Минимальное значение — время сбавить темп и не принимать поспешных решений."
        };
    }

    private static int StableIndex(string seed, int modulo)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(seed));
        var value = BitConverter.ToUInt32(bytes, 0);
        return (int)(value % (uint)modulo);
    }
}