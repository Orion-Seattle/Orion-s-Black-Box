namespace OBB.Core;

/// <summary>
/// Часть копии на конкретном диске (таблица Files). Одна часть на двух дисках — две строки.
/// </summary>
public class StoredFile
{
    public int Id { get; set; }

    public int CopyPartId { get; set; }
    public CopyPart CopyPart { get; set; } = null!;

    public int DiskId { get; set; }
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
    public int Id { get; set; }

    public int FileId { get; set; }
    public StoredFile File { get; set; } = null!;

    /// <summary>Время UTC.</summary>
    public DateTime CheckedAt { get; set; }

    public FileCheckResult Result { get; set; }

    /// <summary>Что получилось при проверке, если сумма не совпала.</summary>
    public string? ActualSha256 { get; set; }
}
