namespace OBB.Core;

/// <summary>Серия вещей одного мира: «Чужой», «Индиана Джонс».</summary>
public class Franchise
{
    public int Id { get; set; }
    public string NameRu { get; set; } = null!;
    public string? NameOriginal { get; set; }

    public ICollection<FranchiseItem> Items { get; } = [];
}

public class FranchiseItem
{
    public int FranchiseId { get; set; }
    public Franchise Franchise { get; set; } = null!;

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int Position { get; set; }
}
