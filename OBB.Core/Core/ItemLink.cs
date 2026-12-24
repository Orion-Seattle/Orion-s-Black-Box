namespace OBB.Core;

/// <summary>
/// Вид связи. Обратное название нужно, чтобы читать связь с другой стороны:
/// «экранизация» и «экранизировано».
/// </summary>
public class LinkKind
{
    public string Key { get; set; } = null!;
    public string NameRu { get; set; } = null!;
    public string NameEn { get; set; } = null!;
    public string ReverseNameRu { get; set; } = null!;
    public string ReverseNameEn { get; set; } = null!;
}

/// <summary>Связь двух вещей любых видов. Порядок частей серии хранит <see cref="Franchise"/>.</summary>
public class ItemLink
{
    public int Id { get; set; }

    public int FromItemId { get; set; }
    public Item FromItem { get; set; } = null!;

    public int ToItemId { get; set; }
    public Item ToItem { get; set; } = null!;

    /// <summary>Ключ из <see cref="LinkKind"/>.</summary>
    public string Kind { get; set; } = null!;

    public string? Why { get; set; }
}
