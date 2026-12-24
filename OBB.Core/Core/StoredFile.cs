namespace OBB.Core;

/// <summary>Часть копии на конкретном диске (таблица Files). Одна часть на двух дисках — две строки.</summary>
public class StoredFile
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid CopyPartId { get; set; }
    public CopyPart CopyPart { get; set; } = null!;

    public Guid DiskId { get; set; }
    public Disk Disk { get; set; } = null!;

    /// <summary>Путь от корня диска, без буквы и начальной косой черты.</summary>
    public string RelativePath { get; set; } = null!;

    public ICollection<FileCheck> Checks { get; } = [];
}

public enum FileCheckResult
{
    Ok,
    Mismatch,
    Missing,
    ReadError
}

public class FileCheck
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid FileId { get; set; }
    public StoredFile File { get; set; } = null!;

    /// <summary>Время UTC.</summary>
    public DateTime CheckedAt { get; set; }

    public FileCheckResult Result { get; set; }

    /// <summary>Что получилось при проверке, если сумма не совпала.</summary>
    public string? ActualSha256 { get; set; }
}
