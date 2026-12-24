namespace OBB.Core;

/// <summary>Жёсткий диск архива. Близнецы 001-A и 001-B делят номер и различаются буквой.</summary>
public class Disk
{
    public int Id { get; set; }
    public int Number { get; set; }

    /// <summary>Одна заглавная латинская буква.</summary>
    public string Twin { get; set; } = null!;

    /// <summary>По нему диск узнаётся, под какой бы буквой Windows его ни подключила.</summary>
    public string? VolumeSerial { get; set; }

    public string? Label { get; set; }
    public long? CapacityBytes { get; set; }
    public DateOnly? PurchasedOn { get; set; }

    /// <summary>Время UTC.</summary>
    public DateTime? LastSeenAt { get; set; }

    public ICollection<StoredFile> Files { get; } = [];
}
