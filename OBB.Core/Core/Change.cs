namespace OBB.Core;

public enum ChangeAction
{
    Created,
    Updated,
    Deleted,

    /// <summary>Страница убрана в корзину.</summary>
    Trashed,
    Restored,

    /// <summary>Страница удалена навсегда. Прежняя её история при этом стирается.</summary>
    Purged
}

/// <summary>
/// Запись истории: что и когда случилось со страницей или с тем, что к ней относится.
/// Пишется сама при каждом сохранении.
/// </summary>
public class Change
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    /// <summary>Страница. Не внешний ключ: запись об удалённой навсегда странице остаётся.</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Вторая страница, если изменилась связь: история видна с обеих сторон.</summary>
    public Guid? OtherSubjectId { get; set; }

    /// <summary>Время UTC, общее для всего, что сохранено вместе.</summary>
    public DateTime ChangedAt { get; set; }

    public ChangeAction Action { get; set; }

    /// <summary>Таблица и строка, которые изменились: сама страница, название, связь, впечатление.</summary>
    public string TableName { get; set; } = null!;
    public Guid RowId { get; set; }

    public ICollection<ChangeField> Fields { get; } = [];
}

/// <summary>Что было и что стало. У удалённой строки записано всё, чтобы её можно было вернуть.</summary>
public class ChangeField
{
    public Guid ChangeId { get; set; }
    public Change Change { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
}
