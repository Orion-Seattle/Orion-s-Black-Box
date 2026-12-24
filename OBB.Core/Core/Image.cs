namespace OBB.Core;

public enum ImageKind
{
    Poster,
    Cover,
    Still,
    Photo,
    Other
}

public class Image
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public ImageKind Kind { get; set; }

    /// <summary>Путь от папки изображений архива.</summary>
    public string RelativePath { get; set; } = null!;

    public string? SourceUrl { get; set; }
    public bool IsMain { get; set; }
}
