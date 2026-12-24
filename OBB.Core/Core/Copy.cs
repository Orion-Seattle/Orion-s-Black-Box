namespace OBB.Core;

public enum CopyClass
{
    MasterGrade,
    UltraFidelity,
    Standard
}

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

/// <summary>Копия вещи: конкретное издание, а не файл.</summary>
public class Copy
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    /// <summary>Ставит владелец. Пусто, пока копия не оценена.</summary>
    public CopyClass? Class { get; set; }

    public string? Edition { get; set; }

    public int? PublisherId { get; set; }
    public Publisher? Publisher { get; set; }

    /// <summary>Исходное описание копии из таблицы, дословно.</summary>
    public string? SourceText { get; set; }

    public ICollection<CopyPart> Parts { get; } = [];
}

public enum PartLayout
{
    /// <summary>Один файл: mkv, flac, epub.</summary>
    File,

    /// <summary>Папка целиком, например диск со структурой BDMV.</summary>
    Folder
}

/// <summary>Часть копии: у фильма обычно одна, у сезона серии, у альбома треки.</summary>
public class CopyPart
{
    public int Id { get; set; }

    public int CopyId { get; set; }
    public Copy Copy { get; set; } = null!;

    public int Position { get; set; }
    public string? Title { get; set; }
    public PartLayout Layout { get; set; }
    public long? SizeBytes { get; set; }

    /// <summary>
    /// SHA-256, 64 строчные шестнадцатеричные цифры. У папки это сумма списка её файлов с их суммами.
    /// </summary>
    public string? Sha256 { get; set; }

    public ICollection<StoredFile> Files { get; } = [];
}
