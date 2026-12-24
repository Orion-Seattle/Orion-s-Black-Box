namespace OBB.Core.Modules.Video;

/// <summary>Ключи связей кино и сериалов. Направление: от фильма к человеку.</summary>
public static class VideoLinks
{
    public const string Director = "director";
    public const string Actor = "actor";
    public const string Writer = "writer";
    public const string Composer = "composer";
    public const string Producer = "producer";
}

/// <summary>Кого сыграл актёр. Ролей в одном фильме бывает несколько.</summary>
public class CastRole
{
    private CastRole()
    {
    }

    public CastRole(Link link, string characterName)
    {
        Link = link;
        LinkId = link.Id;
        CharacterName = characterName;
    }

    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid LinkId { get; private set; }

    /// <summary>Всегда <see cref="VideoLinks.Actor"/>, входит во внешний ключ.</summary>
    public string LinkKind { get; private set; } = VideoLinks.Actor;

    public Link Link { get; private set; } = null!;

    public string CharacterName { get; set; } = null!;
}
