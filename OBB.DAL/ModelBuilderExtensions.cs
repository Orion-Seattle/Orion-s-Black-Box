using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL;

public static class ModelBuilderExtensions
{
    /// <summary>
    /// CHECK на каждую колонку с enum: в базе только известные слова. Вызывается после всех модулей.
    /// </summary>
    public static void AddEnumChecks(this ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                var type = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (!type.IsEnum)
                    continue;

                var column = property.GetColumnName();
                var values = string.Join(",", Enum.GetNames(type).Select(n => $"'{n}'"));
                entity.AddCheckConstraint($"CK_{entity.GetTableName()}_{column}", $"\"{column}\" IN ({values})");
            }
        }
    }

    /// <summary>Ограничение с именем CK_{таблица}_{name}.</summary>
    public static EntityTypeBuilder<T> HasCheck<T>(this EntityTypeBuilder<T> builder, string name, string sql)
        where T : class
    {
        var table = builder.Metadata.GetTableName();
        return builder.ToTable(t => t.HasCheckConstraint($"CK_{table}_{name}", sql));
    }

    /// <summary>Не пустая строка и не одни пробелы. NULL проходит, обязательность задаёт колонка.</summary>
    public static EntityTypeBuilder<T> HasNotBlankCheck<T>(this EntityTypeBuilder<T> builder, params string[] columns)
        where T : class
    {
        foreach (var column in columns)
            builder.HasCheck($"{column}_NotBlank", $"length(trim(\"{column}\")) > 0");

        return builder;
    }

    /// <summary>Число больше нуля. NULL проходит.</summary>
    public static EntityTypeBuilder<T> HasPositiveCheck<T>(this EntityTypeBuilder<T> builder, params string[] columns)
        where T : class
    {
        foreach (var column in columns)
            builder.HasCheck($"{column}_Positive", $"\"{column}\" > 0");

        return builder;
    }

    /// <summary>SHA-256: 64 строчные шестнадцатеричные цифры. NULL проходит.</summary>
    public static EntityTypeBuilder<T> HasSha256Check<T>(this EntityTypeBuilder<T> builder, string column)
        where T : class =>
        builder.HasCheck($"{column}_Hex",
            $"length(\"{column}\") = 64 AND \"{column}\" NOT GLOB '*[^0-9a-f]*'");

    /// <summary>Относительный путь: без буквы диска и без начальной косой черты.</summary>
    public static EntityTypeBuilder<T> HasRelativePathCheck<T>(this EntityTypeBuilder<T> builder, string column)
        where T : class =>
        builder
            .HasNotBlankCheck(column)
            .HasCheck($"{column}_Relative",
                $"substr(\"{column}\", 2, 1) <> ':' AND substr(\"{column}\", 1, 1) NOT IN ('\\', '/')");

    /// <summary>
    /// Неполная дата в колонках {prefix}Year, {prefix}Month, {prefix}Day.
    /// Обязательна она или нет, решает тип свойства.
    /// </summary>
    public static EntityTypeBuilder<T> HasPartialDate<T>(
        this EntityTypeBuilder<T> builder, Expression<Func<T, PartialDate?>> property, string prefix)
        where T : class
    {
        builder.ComplexProperty(property, date =>
        {
            date.Property(d => d.Year).HasColumnName($"{prefix}Year");
            date.Property(d => d.Month).HasColumnName($"{prefix}Month");
            date.Property(d => d.Day).HasColumnName($"{prefix}Day");
        });

        var year = $"\"{prefix}Year\"";
        var month = $"\"{prefix}Month\"";
        var day = $"\"{prefix}Day\"";
        var text = $"printf('%04d-%02d-%02d', {year}, {month}, {day})";

        // '+0 days' заставляет SQLite перевести 31 февраля в март. IS, а не =: при NULL от date() CHECK прошёл бы.
        // NULL в года, месяца и дня CHECK пропускает, поэтому наличие старших частей проверяется отдельно.
        return builder
            .HasCheck($"{prefix}Year", $"{year} BETWEEN -3000 AND 9999 AND {year} <> 0")
            .HasCheck($"{prefix}Month", $"{month} BETWEEN 1 AND 12")
            .HasCheck($"{prefix}MonthHasYear", $"{month} IS NULL OR {year} IS NOT NULL")
            .HasCheck($"{prefix}DayHasMonth", $"{day} IS NULL OR {month} IS NOT NULL")
            .HasCheck($"{prefix}Day",
                $"{day} IS NULL OR ({day} BETWEEN 1 AND 31 AND ({year} < 0 OR date({text}, '+0 days') IS {text}))");
    }

    /// <summary>Имя фильтра, скрывающего корзину. Увидеть её: IgnoreQueryFilters([TrashFilter]).</summary>
    public const string TrashFilter = "Trash";

    /// <summary>Строка видна в запросах, только пока её страница не в корзине.</summary>
    public static EntityTypeBuilder<T> HasTrashFilter<T>(
        this EntityTypeBuilder<T> builder, Expression<Func<T, bool>> isVisible)
        where T : class =>
        builder.HasQueryFilter(TrashFilter, isVisible);

    /// <summary>
    /// Изменения таблицы пишутся в историю. <paramref name="owner"/> — свойство с ключом страницы
    /// или строки, которая сама ведёт к странице (роль → связь → фильм).
    /// </summary>
    public static EntityTypeBuilder<T> HasHistory<T>(
        this EntityTypeBuilder<T> builder, string owner, string? otherPage = null)
        where T : class
    {
        builder.HasAnnotation(HistoryRecorder.OwnerAnnotation, owner);
        if (otherPage is not null)
            builder.HasAnnotation(HistoryRecorder.OtherPageAnnotation, otherPage);

        return builder;
    }

    /// <summary>
    /// Таблица один к одному с <see cref="Subject"/> вида <paramref name="kind"/>.
    /// У <typeparamref name="T"/> должны быть свойства Guid SubjectId и string Kind.
    /// Kind входит во внешний ключ, поэтому строку нельзя прикрепить к странице другого вида.
    /// </summary>
    public static EntityTypeBuilder<T> HasSubjectOfKind<T>(
        this ModelBuilder modelBuilder, string kind, Expression<Func<T, Subject?>> subject)
        where T : class
    {
        var builder = modelBuilder.Entity<T>();

        builder.HasKey("SubjectId");
        builder.Property<string>("Kind").IsRequired();
        builder.HasCheck("Kind", $"\"Kind\" = '{kind.Replace("'", "''")}'");

        builder.HasOne(subject)
            .WithOne()
            .HasForeignKey<T>("SubjectId", "Kind")
            .HasPrincipalKey<Subject>(s => new { s.Id, s.Kind })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasTrashFilter(Expression.Lambda<Func<T, bool>>(
            Expression.Equal(
                Expression.Property(subject.Body, nameof(Subject.DeletedAt)),
                Expression.Constant(null, typeof(DateTime?))),
            subject.Parameters));
        builder.HasHistory("SubjectId");

        return builder;
    }

    /// <summary>
    /// Guid в ключах выдаётся в коде. Иначе EF счёл бы новую строку с готовым ключом, добавленную
    /// к загруженной странице, изменённой. Вызывается после всех модулей.
    /// </summary>
    public static void UseAssignedGuidKeys(this ModelBuilder modelBuilder)
    {
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.FindPrimaryKey()?.Properties ?? [])
            {
                if (property.ClrType == typeof(Guid))
                    property.ValueGenerated = ValueGenerated.Never;
            }
        }
    }
}
