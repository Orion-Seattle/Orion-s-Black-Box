namespace OBB.Core;

public class Title
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public int Position { get; set; }
    public string Text { get; set; } = null!;

    /// <summary>У отечественного предмета одно название бывает и русским, и оригинальным.</summary>
    public bool IsRussian { get; set; }
    public bool IsOriginal { get; set; }
}

/// <summary>Название до записи в архив, см. <see cref="Subject.SetTitles"/>.</summary>
public sealed record TitleText(string Text, bool IsRussian = false, bool IsOriginal = false);
