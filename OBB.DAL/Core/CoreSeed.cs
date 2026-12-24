using OBB.Core;

namespace OBB.DAL.Core;

/// <summary>Начальные строки справочников ядра. Id жанров менять нельзя.</summary>
public static class CoreSeed
{
    public static IReadOnlyCollection<LinkKind> LinkKinds { get; } =
    [
        new()
        {
            Key = "atmosphere", NameRu = "Продолжает атмосферу", NameEn = "Continues the atmosphere",
            ReverseNameRu = "Его атмосферу продолжает", ReverseNameEn = "Atmosphere continued by"
        },
        new()
        {
            Key = "inspired", NameRu = "Вдохновлено", NameEn = "Inspired by",
            ReverseNameRu = "Вдохновило", ReverseNameEn = "Inspired"
        }
    ];

    public static IReadOnlyCollection<Genre> Genres { get; } =
    [
        new() { Id = 1, NameRu = "Боевик", NameEn = "Action" },
        new() { Id = 2, NameRu = "Приключения", NameEn = "Adventure" },
        new() { Id = 3, NameRu = "Фантастика", NameEn = "Sci-Fi" },
        new() { Id = 4, NameRu = "Фэнтези", NameEn = "Fantasy" },
        new() { Id = 5, NameRu = "Триллер", NameEn = "Thriller" },
        new() { Id = 6, NameRu = "Ужасы", NameEn = "Horror" },
        new() { Id = 7, NameRu = "Детектив", NameEn = "Mystery" },
        new() { Id = 8, NameRu = "Мистика", NameEn = "Supernatural" },
        new() { Id = 9, NameRu = "Криминал", NameEn = "Crime" },
        new() { Id = 10, NameRu = "Драма", NameEn = "Drama" },
        new() { Id = 11, NameRu = "Комедия", NameEn = "Comedy" },
        new() { Id = 12, NameRu = "Мелодрама", NameEn = "Romance" },
        new() { Id = 13, NameRu = "Анимация", NameEn = "Animation" },
        new() { Id = 14, NameRu = "Семейный", NameEn = "Family" },
        new() { Id = 15, NameRu = "История", NameEn = "History" },
        new() { Id = 16, NameRu = "Военный", NameEn = "War" },
        new() { Id = 17, NameRu = "Биография", NameEn = "Biography" },
        new() { Id = 18, NameRu = "Документальный", NameEn = "Documentary" },
        new() { Id = 19, NameRu = "Музыка", NameEn = "Music" },
        new() { Id = 20, NameRu = "Вестерн", NameEn = "Western" },
        new() { Id = 21, NameRu = "Пеплум", NameEn = "Peplum" },
        new() { Id = 22, NameRu = "Антиутопия", NameEn = "Dystopia" }
    ];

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
