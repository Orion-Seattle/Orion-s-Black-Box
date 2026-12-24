namespace OBB.Core;

/// <summary>Роль в создании вещи (режиссёр, автор). Строки добавляет модуль.</summary>
public class CreditRole
{
    public string Key { get; set; } = null!;
    public string NameRu { get; set; } = null!;
    public string NameEn { get; set; } = null!;
}

public class Credit
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    /// <summary>Ключ из <see cref="CreditRole"/>.</summary>
    public string Role { get; set; } = null!;

    /// <summary>Порядок в титрах внутри роли.</summary>
    public int Position { get; set; }
}
