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
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public ImageKind Kind { get; set; }

    /// <summary>Путь от папки изображений архива.</summary>
    public string RelativePath { get; set; } = null!;

    public string? SourceUrl { get; set; }
    public bool IsMain { get; set; }
}
