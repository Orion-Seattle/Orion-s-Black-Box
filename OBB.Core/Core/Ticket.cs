namespace OBB.Core;

/// <summary>След одного просмотра, прочтения или прослушивания.</summary>
public class Ticket
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    /// <summary>Пусто, если смотрели не из архива, например в кинотеатре.</summary>
    public int? CopyId { get; set; }
    public Copy? Copy { get; set; }

    public PartialDate Watched { get; set; } = null!;

    /// <summary>От 1 до 10.</summary>
    public int? Rating { get; set; }

    public string? Words { get; set; }

    public ICollection<TicketCompanion> Companions { get; } = [];
}

/// <summary>Тот, с кем смотрели.</summary>
public class Companion
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<TicketCompanion> Tickets { get; } = [];
}

public class TicketCompanion
{
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public int CompanionId { get; set; }
    public Companion Companion { get; set; } = null!;
}
