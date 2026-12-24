namespace OBB.Core.Modules.Films;

/// <summary>То, что есть только у фильма и не зависит от копии. Один к одному с <see cref="OBB.Core.Item"/>.</summary>
public class Film
{
    public const string KindKey = "film";

    public int ItemId { get; set; }

    /// <summary>
    /// Всегда <see cref="KindKey"/>. Входит во внешний ключ, чтобы база не прикрепила фильм к вещи другого вида.
    /// </summary>
    public string Kind { get; private set; } = KindKey;

    public Item Item { get; set; } = null!;

    /// <summary>Номер в IMDb вида tt0084787: однозначно говорит, какой это фильм.</summary>
    public string? ImdbId { get; set; }
}
