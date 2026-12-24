namespace OBB.Core;

public class ItemTitle
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int Position { get; set; }
    public string Text { get; set; } = null!;

    /// <summary>У отечественной вещи одно название бывает и русским, и оригинальным.</summary>
    public bool IsRussian { get; set; }
    public bool IsOriginal { get; set; }
}

/// <summary>Название до записи в архив, см. <see cref="Item.SetTitles"/>.</summary>
public sealed record TitleText(string Text, bool IsRussian = false, bool IsOriginal = false);
