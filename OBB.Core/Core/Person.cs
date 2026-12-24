namespace OBB.Core;

/// <summary>Даты жизни человека. Кем он был, говорят связи: актёр, автор, музыкант.</summary>
public class Person
{
    private Person()
    {
    }

    public Person(Subject subject)
    {
        Subject = subject;
        SubjectId = subject.Id;
    }

    public Guid SubjectId { get; private set; }

    /// <summary>Всегда <see cref="CoreKinds.Person"/>, входит во внешний ключ.</summary>
    public string Kind { get; private set; } = CoreKinds.Person;

    public Subject Subject { get; private set; } = null!;

    public PartialDate? Born { get; set; }
    public PartialDate? Died { get; set; }
}
