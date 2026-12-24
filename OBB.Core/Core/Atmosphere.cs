namespace OBB.Core;

public class Atmosphere
{
    public int Id { get; set; }
    public string NameRu { get; set; } = null!;
    public string NameEn { get; set; } = null!;

    public ICollection<ItemAtmosphere> Items { get; } = [];
}

public class ItemAtmosphere
{
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int AtmosphereId { get; set; }
    public Atmosphere Atmosphere { get; set; } = null!;

    /// <summary>От 1 (оттенок) до 5 (ради этого и смотрят).</summary>
    public int Strength { get; set; }
}
