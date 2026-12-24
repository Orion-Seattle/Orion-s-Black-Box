namespace OBB.Core;

/// <summary>
/// Произведение: то, что можно открыть. Фильм, песня, книга, игра. Один к одному с <see cref="OBB.Core.Subject"/>.
/// </summary>
public class Work
{
    private Work()
    {
    }

    public Work(Subject subject, PartialDate released)
    {
        Subject = subject;
        SubjectId = subject.Id;
        Kind = subject.Kind;
        Released = released;
    }

    public Guid SubjectId { get; private set; }
    public string Kind { get; private set; } = null!;

    /// <summary>Всегда true. Входит во внешний ключ на вид, чтобы база не дала файлов актёру.</summary>
    public bool IsWork { get; private set; } = true;

    public Subject Subject { get; private set; } = null!;

    public PartialDate Released { get; set; } = null!;

    /// <summary>Почему это в архиве, словами владельца.</summary>
    public string? WhyHere { get; set; }

    /// <summary>Какой копией хочется заменить нынешнюю.</summary>
    public string? WishNote { get; set; }

    public ICollection<Copy> Copies { get; } = [];

    /// <summary>Файлы, внутри которых лежит произведение: песня в файле альбома, серия в файле сезона.</summary>
    public ICollection<PartContent> ContainedIn { get; } = [];
}
