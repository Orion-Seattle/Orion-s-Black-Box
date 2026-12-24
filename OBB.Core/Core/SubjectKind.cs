namespace OBB.Core;

/// <summary>Вид страницы. Общие виды даёт ядро, остальные (фильм, песня) приносит модуль.</summary>
public class SubjectKind
{
    public string Key { get; set; } = null!;
    public string NameRu { get; set; } = null!;
    public string NameEn { get; set; } = null!;

    /// <summary>Произведение: его можно открыть, и только у него бывают копии и файлы.</summary>
    public bool IsWork { get; set; }
}

/// <summary>Виды, общие для всех модулей.</summary>
public static class CoreKinds
{
    public const string Person = "person";
    public const string Group = "group";
    public const string Company = "company";
    public const string Franchise = "franchise";
    public const string Genre = "genre";
    public const string Atmosphere = "atmosphere";
}
