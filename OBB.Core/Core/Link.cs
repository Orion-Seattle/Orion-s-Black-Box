namespace OBB.Core;

/// <summary>
/// Вид связи: «режиссёр», «та же атмосфера» или придуманный владельцем.
/// Без обратного названия связь с обеих сторон читается одинаково.
/// </summary>
public class LinkKind
{
    public string Key { get; set; } = null!;
    public string NameRu { get; set; } = null!;

    /// <summary>Пусто бывает только у вида, созданного владельцем.</summary>
    public string? NameEn { get; set; }

    public string? ReverseNameRu { get; set; }
    public string? ReverseNameEn { get; set; }

    /// <summary>Создан владельцем в программе, а не модулем.</summary>
    public bool IsCustom { get; set; }
}

/// <summary>Разрешение: связь этого вида может вести от такого предмета к такому.</summary>
public class LinkRule
{
    public string LinkKind { get; set; } = null!;
    public string FromKind { get; set; } = null!;
    public string ToKind { get; set; } = null!;
}

/// <summary>
/// Связь двух страниц. Направление: от целого или произведения к части или участнику
/// (фильм → актёр, альбом → песня, франшиза → фильм).
/// </summary>
public class Link
{
    private Link()
    {
    }

    public Link(Subject from, Subject to, string kind)
    {
        (From, FromId, FromKind) = (from, from.Id, from.Kind);
        (To, ToId, ToKind) = (to, to.Id, to.Kind);
        Kind = kind;
    }

    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid FromId { get; private set; }
    public string FromKind { get; private set; } = null!;
    public Subject From { get; private set; } = null!;

    public Guid ToId { get; private set; }
    public string ToKind { get; private set; } = null!;
    public Subject To { get; private set; } = null!;

    /// <summary>Ключ из <see cref="LinkKind"/>.</summary>
    public string Kind { get; private set; } = null!;

    /// <summary>Место среди связей того же вида у From: порядок в титрах, номер песни.</summary>
    public int? Position { get; set; }

    /// <summary>От 1 (оттенок) до 5 (самое главное).</summary>
    public int? Strength { get; set; }

    /// <summary>Почему связано, словами владельца.</summary>
    public string? Note { get; set; }

    /// <summary>Например, с какого года музыкант в группе.</summary>
    public PartialDate? Started { get; set; }
    public PartialDate? Ended { get; set; }
}
