namespace OBB.Core;

/// <summary>Впечатление или размышление владельца. Можно написать на любой странице.</summary>
public class Impression
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public DateOnly? WrittenOn { get; set; }
    public string Text { get; set; } = null!;
}
