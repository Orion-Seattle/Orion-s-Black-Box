namespace OBB.Core;

public class Genre
{
    public int Id { get; set; }
    public string NameRu { get; set; } = null!;
    public string NameEn { get; set; } = null!;

    public ICollection<ItemGenre> Items { get; } = [];
}

public class ItemGenre
{
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;

    public int Position { get; set; }
}
