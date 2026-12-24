namespace OBB.Core;

public enum CopyClass
{
    MasterGrade,
    UltraFidelity,
    Standard
}

/// <summary>Копия произведения: конкретное издание, а не файл.</summary>
public class Copy
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid WorkId { get; set; }
    public Work Work { get; set; } = null!;

    /// <summary>Ставит владелец. Пусто, пока копия не оценена.</summary>
    public CopyClass? Class { get; set; }

    public string? Edition { get; set; }

    /// <summary>Издатель, его страница в архиве.</summary>
    public Guid? PublisherId { get; set; }
    public Subject? Publisher { get; set; }

    /// <summary>Исходное описание копии из таблицы, дословно.</summary>
    public string? SourceText { get; set; }

    public ICollection<CopyPart> Parts { get; } = [];
}

public enum PartLayout
{
    /// <summary>Один файл: mkv, flac, epub.</summary>
    File,

    /// <summary>Папка целиком: диск BDMV, игра.</summary>
    Folder
}

/// <summary>Часть копии: у фильма обычно одна, у сезона серии, у альбома файлы песен.</summary>
public class CopyPart
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid CopyId { get; set; }
    public Copy Copy { get; set; } = null!;

    public int Position { get; set; }
    public PartLayout Layout { get; set; }

    /// <summary>Что запускать внутри папки: BDMV\index.bdmv, game.exe. У файла пусто.</summary>
    public string? EntryPath { get; set; }

    public long? SizeBytes { get; set; }

    /// <summary>
    /// SHA-256, 64 строчные шестнадцатеричные цифры. У папки это сумма списка её файлов с их суммами.
    /// </summary>
    public string? Sha256 { get; set; }

    public ICollection<PartContent> Contents { get; } = [];
    public ICollection<StoredFile> Files { get; } = [];
}

/// <summary>Какие произведения лежат в части: песни одного файла альбома, две серии в одном файле.</summary>
public class PartContent
{
    public Guid CopyPartId { get; set; }
    public CopyPart CopyPart { get; set; } = null!;

    public Guid WorkId { get; set; }
    public Work Work { get; set; } = null!;

    public int Position { get; set; }
}
