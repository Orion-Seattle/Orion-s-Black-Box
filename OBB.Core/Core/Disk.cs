namespace OBB.Core;

/// <summary>Жёсткий диск архива.</summary>
public class Disk
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <summary>Что написано на самом диске, чтобы найти его руками: «001».</summary>
    public string Name { get; set; } = null!;

    /// <summary>По нему диск узнаётся, под какой бы буквой Windows его ни подключила.</summary>
    public string? VolumeSerial { get; set; }

    public long? CapacityBytes { get; set; }
    public DateOnly? PurchasedOn { get; set; }

    /// <summary>Время UTC.</summary>
    public DateTime? LastSeenAt { get; set; }

    public ICollection<StoredFile> Files { get; } = [];
}
