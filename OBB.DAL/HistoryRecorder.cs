using System.Globalization;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using OBB.Core;

namespace OBB.DAL;

/// <summary>
/// Пишет историю для таблиц, отмеченных HasHistory. Записи сохраняются вместе с самими изменениями:
/// либо всё, либо ничего.
/// </summary>
internal static class HistoryRecorder
{
    public const string OwnerAnnotation = "Obb:HistoryOwner";
    public const string OtherPageAnnotation = "Obb:HistoryOtherPage";

    private static readonly MethodInfo LoadMethod =
        typeof(HistoryRecorder).GetMethod(nameof(LoadRows), BindingFlags.NonPublic | BindingFlags.Static)!;

    /// <summary>
    /// Добавляет записи в контекст. Всё, что тронуто в истории, складывает в <paramref name="history"/>
    /// по ходу дела: забыть это нужно и тогда, когда сама запись прервалась на середине.
    /// </summary>
    public static void Record(DbContext db, List<EntityEntry> history)
    {
        db.ChangeTracker.DetectChanges();
        db.ChangeTracker.CascadeChanges();
        LoadRowsDeletedByDatabase(db);

        var entries = Changed(db);
        var created = Pages(entries, EntityState.Added);
        var purged = Pages(entries, EntityState.Deleted);
        var now = DateTime.UtcNow;

        foreach (var entry in entries.Where(e => !purged.Contains(PageOf(db, e).Page)))
        {
            var (page, other) = PageOf(db, entry);
            if (other is { } id && purged.Contains(id))
                continue;

            // Всё, что появилось вместе со страницей, — это одно событие: страница создана.
            var isPage = entry.Entity is Subject;
            if (!isPage && created.Contains(page) && (other is null || created.Contains(other.Value)))
                continue;

            var action = ActionOf(entry);
            var change = NewChange(entry, page, other, now, action);
            AddFields(change, entry);

            if (action != ChangeAction.Updated || change.Fields.Count > 0)
                history.Add(db.Add(change));
        }

        foreach (var entry in entries.Where(e => e.Entity is Subject && e.State == EntityState.Deleted))
            Purge(db, entry, now, history);
    }

    /// <summary>Сохранить не удалось: записи не должны попасть в следующую попытку.</summary>
    public static void Forget(DbContext db, List<EntityEntry> history)
    {
        foreach (var change in history.Select(e => e.Entity).OfType<Change>())
        {
            foreach (var field in change.Fields.ToList())
                db.Entry(field).State = EntityState.Detached;
        }

        foreach (var entry in history)
            entry.State = EntityState.Detached;
    }

    private static List<EntityEntry> Changed(DbContext db) =>
        db.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Where(e => e.Metadata.FindAnnotation(OwnerAnnotation) is not null)
            .ToList();

    private static HashSet<Guid> Pages(List<EntityEntry> entries, EntityState state) =>
        entries.Where(e => e.State == state).Select(e => e.Entity).OfType<Subject>().Select(s => s.Id).ToHashSet();

    private static ChangeAction ActionOf(EntityEntry entry)
    {
        if (entry.State == EntityState.Added)
            return ChangeAction.Created;
        if (entry.State == EntityState.Deleted)
            return ChangeAction.Deleted;

        if (entry.Entity is Subject subject)
        {
            var wasInTrash = entry.OriginalValues[nameof(Subject.DeletedAt)] is not null;
            if (wasInTrash != subject.DeletedAt is not null)
                return wasInTrash ? ChangeAction.Restored : ChangeAction.Trashed;
        }

        return ChangeAction.Updated;
    }

    private static Change NewChange(EntityEntry entry, Guid page, Guid? other, DateTime now, ChangeAction action) =>
        new()
        {
            SubjectId = page,
            OtherSubjectId = other,
            ChangedAt = now,
            Action = action,
            TableName = entry.Metadata.GetTableName()!,
            RowId = (Guid)entry.Property(entry.Metadata.FindPrimaryKey()!.Properties.Single().Name).CurrentValue!
        };

    /// <summary>У созданной строки значений не пишем: они и так в базе.</summary>
    private static void AddFields(Change change, EntityEntry entry)
    {
        if (entry.State == EntityState.Added)
            return;

        var before = Values(entry, original: true);
        var after = entry.State == EntityState.Deleted ? [] : Values(entry, original: false);

        foreach (var name in before.Keys.Union(after.Keys))
        {
            var (old, current) = (before.GetValueOrDefault(name), after.GetValueOrDefault(name));
            if (old != current)
                change.Fields.Add(new ChangeField { Name = name, OldValue = old, NewValue = current });
        }
    }

    private static Dictionary<string, string?> Values(EntityEntry entry, bool original)
    {
        var values = original ? entry.OriginalValues : entry.CurrentValues;
        var result = entry.Metadata.GetProperties()
            .Where(p => !p.IsPrimaryKey() && p.Name != nameof(Subject.DeletedAt))
            .ToDictionary(p => p.Name, p => Text(values[p]));

        // Единственный составной тип в модели — неполная дата. У пустой EF отдаёт год 0, в базе он запрещён.
        foreach (var date in entry.Metadata.GetComplexProperties())
        {
            var parts = date.ComplexType;
            var year = values[parts.FindProperty(nameof(PartialDate.Year))!];
            result[date.Name] = year is null or 0
                ? null
                : Text(new PartialDate(
                    (int)year,
                    (int?)values[parts.FindProperty(nameof(PartialDate.Month))!],
                    (int?)values[parts.FindProperty(nameof(PartialDate.Day))!]));
        }

        return result;
    }

    private static string? Text(object? value) => value switch
    {
        null => null,
        PartialDate { Day: not null } d => $"{d.Year:0000}-{d.Month:00}-{d.Day:00}",
        PartialDate { Month: not null } d => $"{d.Year:0000}-{d.Month:00}",
        PartialDate d => $"{d.Year:0000}",
        DateTime d => d.ToString("O", CultureInfo.InvariantCulture),
        DateOnly d => d.ToString("O", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)
    };

    /// <summary>Страница, к которой относится строка, и вторая страница, если строка — связь.</summary>
    private static (Guid Page, Guid? Other) PageOf(DbContext db, EntityEntry entry)
    {
        var owner = (string)entry.Metadata.FindAnnotation(OwnerAnnotation)!.Value!;
        var id = (Guid)entry.Property(owner).CurrentValue!;
        var principal = entry.Metadata.GetForeignKeys()
            .FirstOrDefault(k => k.Properties.Any(p => p.Name == owner))?.PrincipalEntityType;

        // У страницы и у таблиц один к одному с ней ключ и есть ключ страницы.
        if (principal is null || IsPageKey(principal) || IsPageKey(entry.Metadata))
        {
            var other = (string?)entry.Metadata.FindAnnotation(OtherPageAnnotation)?.Value;
            return (id, other is null ? null : (Guid)entry.Property(other).CurrentValue!);
        }

        var parent = FindTracked(db, principal, id);
        if (parent is null)
        {
            Load(db, principal, principal.FindPrimaryKey()!.Properties.Single().Name, id);
            parent = FindTracked(db, principal, id)
                ?? throw new InvalidOperationException($"Не найдена строка {principal.DisplayName()} {id}.");
        }

        return PageOf(db, parent);
    }

    private static bool IsPageKey(IEntityType type) =>
        type.FindAnnotation(OwnerAnnotation)?.Value is string owner
        && type.FindPrimaryKey()!.Properties is [var key] && key.Name == owner;

    private static EntityEntry? FindTracked(DbContext db, IEntityType type, Guid id) =>
        db.ChangeTracker.Entries().FirstOrDefault(e =>
            e.Metadata == type && id.Equals(e.Property(type.FindPrimaryKey()!.Properties.Single().Name).CurrentValue));

    /// <summary>
    /// Каскад в базе удалил бы незагруженные строки молча. Загружаем их, чтобы они попали в историю.
    /// Удаление страницы навсегда не в счёт: её история стирается.
    /// </summary>
    private static void LoadRowsDeletedByDatabase(DbContext db)
    {
        var queue = new Queue<EntityEntry>(Changed(db)
            .Where(e => e.State == EntityState.Deleted && e.Entity is not Subject));
        var seen = queue.Select(e => e.Entity).ToHashSet(ReferenceEqualityComparer.Instance);

        while (queue.TryDequeue(out var parent))
        {
            var keys = parent.Metadata.GetReferencingForeignKeys()
                .Where(k => k.DeleteBehavior == DeleteBehavior.Cascade)
                .Where(k => k.DeclaringEntityType.FindAnnotation(OwnerAnnotation) is not null);

            foreach (var key in keys)
            {
                var id = (Guid)parent.Property(parent.Metadata.FindPrimaryKey()!.Properties.Single().Name).CurrentValue!;
                Load(db, key.DeclaringEntityType, key.Properties.Single(p => p.ClrType == typeof(Guid)).Name, id);
            }

            db.ChangeTracker.CascadeChanges();
            foreach (var entry in Changed(db).Where(e => e.State == EntityState.Deleted && e.Entity is not Subject))
            {
                if (seen.Add(entry.Entity))
                    queue.Enqueue(entry);
            }
        }
    }

    private static void Load(DbContext db, IEntityType type, string property, Guid id) =>
        LoadMethod.MakeGenericMethod(type.ClrType).Invoke(null, [db, property, id]);

    private static void LoadRows<T>(DbContext db, string property, Guid id) where T : class =>
        db.Set<T>().IgnoreQueryFilters().Where(e => EF.Property<Guid>(e, property) == id).Load();

    private static void Purge(DbContext db, EntityEntry entry, DateTime now, List<EntityEntry> history)
    {
        var page = (Subject)entry.Entity;
        if (entry.OriginalValues[nameof(Subject.DeletedAt)] is null)
            throw new InvalidOperationException("Навсегда удаляют только из корзины: сначала MoveToTrash().");

        var titles = db.Set<Title>().IgnoreQueryFilters().AsNoTracking()
            .Where(t => t.SubjectId == page.Id).OrderBy(t => t.Position).Select(t => t.Text).ToList();

        var old = db.Set<Change>().Where(c => c.SubjectId == page.Id || c.OtherSubjectId == page.Id).ToList();
        history.AddRange(old.Select(c => db.Entry(c)));
        db.RemoveRange(old);

        var change = NewChange(entry, page.Id, null, now, ChangeAction.Purged);
        change.Fields.Add(new ChangeField { Name = "Title", OldValue = string.Join(" / ", titles) });
        history.Add(db.Add(change));
    }
}
