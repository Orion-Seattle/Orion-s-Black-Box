namespace OBB.Core;

/// <summary>Предмет архива, у которого есть своя страница: фильм, песня, актёр, франшиза, жанр.</summary>
public class Subject
{
    private readonly List<Title> _titles = [];

    private Subject()
    {
    }

    public Subject(string kind, params TitleText[] titles)
    {
        Kind = kind;
        SetTitles(titles);
    }

    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <summary>Ключ из <see cref="SubjectKind"/>. После создания не меняется.</summary>
    public string Kind { get; private set; } = null!;

    public string? Description { get; set; }

    /// <summary>Время UTC.</summary>
    public DateTime AddedAt { get; private set; } = DateTime.UtcNow;

    public IReadOnlyCollection<Title> Titles => _titles;

    public ICollection<Image> Images { get; } = [];
    public ICollection<Link> LinksFrom { get; } = [];
    public ICollection<Link> LinksTo { get; } = [];
    public ICollection<Impression> Impressions { get; } = [];

    /// <summary>
    /// Заменяет все названия. Порядок аргументов становится порядком показа.
    /// У загруженного из базы предмета <see cref="Titles"/> должны быть загружены.
    /// </summary>
    public void SetTitles(params TitleText[] titles)
    {
        if (titles.Length == 0)
            throw new ArgumentException("Нужно хотя бы одно название.", nameof(titles));

        if (titles.Any(t => string.IsNullOrWhiteSpace(t.Text)))
            throw new ArgumentException("Название не может быть пустым.", nameof(titles));

        if (titles.Count(t => t.IsRussian) > 1)
            throw new ArgumentException("Русское название может быть только одно.", nameof(titles));

        if (titles.Count(t => t.IsOriginal) > 1)
            throw new ArgumentException("Оригинальное название может быть только одно.", nameof(titles));

        if (titles.DistinctBy(t => t.Text.Trim()).Count() != titles.Length)
            throw new ArgumentException("Названия не должны повторяться.", nameof(titles));

        _titles.Clear();
        _titles.AddRange(titles.Select((t, index) => new Title
        {
            Position = index + 1,
            Text = t.Text.Trim(),
            IsRussian = t.IsRussian,
            IsOriginal = t.IsOriginal
        }));
    }

    /// <summary>Названия через «/» в порядке владельца: «Нечто / The Thing».</summary>
    public string GetDisplayTitle() =>
        string.Join(" / ", _titles.OrderBy(t => t.Position).Select(t => t.Text));
}
