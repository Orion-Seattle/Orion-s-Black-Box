namespace OBB.Core;

/// <summary>
/// Вещь архива любого вида. Своё у каждого вида лежит в таблице модуля.
/// </summary>
public class Item
{
    private readonly List<ItemTitle> _titles = [];

    private Item()
    {
    }

    public Item(string kind, PartialDate released, params TitleText[] titles)
    {
        Kind = kind;
        Released = released;
        SetTitles(titles);
    }

    public int Id { get; private set; }

    /// <summary>Ключ из <see cref="ItemKind"/>. После создания не меняется.</summary>
    public string Kind { get; private set; } = null!;

    public PartialDate Released { get; set; } = null!;

    public string? Description { get; set; }

    /// <summary>Почему эта вещь в архиве, словами владельца.</summary>
    public string? WhyHere { get; set; }

    /// <summary>Какую копию хочется найти вместо нынешней.</summary>
    public string? WishNote { get; set; }

    public DateOnly? HuntStartedOn { get; set; }

    /// <summary>Номер в коллекции. Нет номера, значит вещь в розыске.</summary>
    public CollectionNumber? CollectionNumber { get; set; }

    public IReadOnlyCollection<ItemTitle> Titles => _titles;

    public ICollection<Credit> Credits { get; } = [];
    public ICollection<ItemGenre> Genres { get; } = [];
    public ICollection<FranchiseItem> Franchises { get; } = [];
    public ICollection<Image> Images { get; } = [];
    public ICollection<ItemAtmosphere> Atmospheres { get; } = [];
    public ICollection<ItemLink> LinksFrom { get; } = [];
    public ICollection<ItemLink> LinksTo { get; } = [];
    public ICollection<Copy> Copies { get; } = [];
    public ICollection<Ticket> Tickets { get; } = [];

    /// <summary>
    /// Заменяет все названия. Порядок аргументов становится порядком показа.
    /// У загруженной из базы вещи <see cref="Titles"/> должны быть загружены.
    /// </summary>
    public void SetTitles(params TitleText[] titles)
    {
        if (titles.Any(t => string.IsNullOrWhiteSpace(t.Text)))
            throw new ArgumentException("Название не может быть пустым.", nameof(titles));

        if (titles.Count(t => t.IsRussian) != 1)
            throw new ArgumentException("Нужно ровно одно русское название.", nameof(titles));

        if (titles.Count(t => t.IsOriginal) != 1)
            throw new ArgumentException("Нужно ровно одно оригинальное название.", nameof(titles));

        if (titles.DistinctBy(t => t.Text.Trim()).Count() != titles.Length)
            throw new ArgumentException("Названия не должны повторяться.", nameof(titles));

        _titles.Clear();
        _titles.AddRange(titles.Select((t, index) => new ItemTitle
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
