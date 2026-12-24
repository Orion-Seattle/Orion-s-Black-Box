using OBB.Core;

namespace OBB.DAL.Core;

/// <summary>Начальные строки справочников ядра.</summary>
public static class CoreSeed
{
    public static IReadOnlyCollection<SubjectKind> SubjectKinds { get; } =
    [
        new() { Key = CoreKinds.Person, NameRu = "Человек", NameEn = "Person" },
        new() { Key = CoreKinds.Group, NameRu = "Группа", NameEn = "Group" },
        new() { Key = CoreKinds.Company, NameRu = "Компания", NameEn = "Company" },
        new() { Key = CoreKinds.Franchise, NameRu = "Франшиза", NameEn = "Franchise" },
        new() { Key = CoreKinds.Genre, NameRu = "Жанр", NameEn = "Genre" },
        new() { Key = CoreKinds.Atmosphere, NameRu = "Атмосфера", NameEn = "Atmosphere" }
    ];

    public static IReadOnlyCollection<LinkKind> LinkKinds { get; } =
    [
        new()
        {
            Key = "genre", NameRu = "Жанр", NameEn = "Genre",
            ReverseNameRu = "В этом жанре", ReverseNameEn = "In this genre"
        },
        new()
        {
            Key = "atmosphere", NameRu = "Атмосфера", NameEn = "Atmosphere",
            ReverseNameRu = "С этой атмосферой", ReverseNameEn = "With this atmosphere"
        },
        new()
        {
            Key = "includes", NameRu = "Включает", NameEn = "Includes",
            ReverseNameRu = "Входит в", ReverseNameEn = "Part of"
        },
        new()
        {
            Key = "member", NameRu = "Участник", NameEn = "Member",
            ReverseNameRu = "Состоит в", ReverseNameEn = "Member of"
        },
        new()
        {
            Key = "inspired", NameRu = "Вдохновлено", NameEn = "Inspired by",
            ReverseNameRu = "Вдохновило", ReverseNameEn = "Inspired"
        },
        new() { Key = "same_mood", NameRu = "То же чувство", NameEn = "Same feeling" }
    ];

    /// <summary>Правила, не зависящие от подключённых модулей.</summary>
    public static IReadOnlyCollection<LinkRule> LinkRules { get; } =
    [
        new() { LinkKind = "member", FromKind = CoreKinds.Group, ToKind = CoreKinds.Person },
        new() { LinkKind = "includes", FromKind = CoreKinds.Franchise, ToKind = CoreKinds.Franchise }
    ];

    /// <summary>
    /// Правила для любых видов, что бы модули ни принесли. Жанр и атмосфера сами служат метками,
    /// поэтому связи по чувству ведут только между остальными страницами.
    /// </summary>
    public static IEnumerable<LinkRule> CommonLinkRules(IReadOnlyCollection<SubjectKind> subjectKinds)
    {
        var kinds = subjectKinds.Select(k => k.Key)
            .Where(k => k is not (CoreKinds.Genre or CoreKinds.Atmosphere))
            .ToList();

        foreach (var kind in kinds)
        {
            yield return new() { LinkKind = "genre", FromKind = kind, ToKind = CoreKinds.Genre };
            yield return new() { LinkKind = "atmosphere", FromKind = kind, ToKind = CoreKinds.Atmosphere };

            foreach (var other in kinds)
            {
                yield return new() { LinkKind = "same_mood", FromKind = kind, ToKind = other };
                yield return new() { LinkKind = "inspired", FromKind = kind, ToKind = other };
            }
        }

        foreach (var work in subjectKinds.Where(k => k.IsWork))
            yield return new() { LinkKind = "includes", FromKind = CoreKinds.Franchise, ToKind = work.Key };
    }

    public static IReadOnlyCollection<Language> Languages { get; } =
    [
        new() { Code = "rus", NameRu = "Русский", NameEn = "Russian" },
        new() { Code = "ukr", NameRu = "Украинский", NameEn = "Ukrainian" },
        new() { Code = "eng", NameRu = "Английский", NameEn = "English" },
        new() { Code = "jpn", NameRu = "Японский", NameEn = "Japanese" },
        new() { Code = "fra", NameRu = "Французский", NameEn = "French" },
        new() { Code = "deu", NameRu = "Немецкий", NameEn = "German" },
        new() { Code = "spa", NameRu = "Испанский", NameEn = "Spanish" },
        new() { Code = "ita", NameRu = "Итальянский", NameEn = "Italian" },
        new() { Code = "kor", NameRu = "Корейский", NameEn = "Korean" },
        new() { Code = "zho", NameRu = "Китайский", NameEn = "Chinese" }
    ];
}
