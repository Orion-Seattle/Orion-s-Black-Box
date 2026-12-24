namespace OBB.Core;

/// <summary>
/// Вид вещи (фильм, книга). Строки добавляет модуль, ядро видов не знает.
/// </summary>
public class ItemKind
{
    public string Key { get; set; } = null!;
    public string NameRu { get; set; } = null!;
    public string NameEn { get; set; } = null!;
}
