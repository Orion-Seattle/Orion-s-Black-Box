using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

/// <summary>
/// Схемы в docs/schema.md строятся из модели базы. Чтобы обновить файл после изменения базы,
/// нужно запустить тесты с переменной окружения OBB_UPDATE_SCHEMA=1.
/// </summary>
public sealed class SchemaDocTests : IDisposable
{
    private sealed record Section(string Title, string Text, string[] Tables);

    private static readonly Section[] Sections =
    [
        new("Страницы",
            "Всё, что показывает страница сама о себе: названия, картинки, впечатления владельца.",
            ["SubjectKinds", "Subjects", "Titles", "Images", "Impressions", "People"]),
        new("Связи",
            "Любые две страницы соединяет строка в `Links`. Что с чем можно соединить, говорит `LinkRules`.",
            ["LinkKinds", "LinkRules", "Links", "CastRoles"]),
        new("Копии, файлы и диски",
            "Есть только у того, что можно открыть: произведение → копия → часть → файл на диске.",
            ["Works", "Copies", "CopyParts", "PartContents", "Files", "Disks", "FileChecks"]),
        new("Видео",
            "Технические данные, которые программа читает из файла сама.",
            ["VideoParts", "AudioTracks", "SubtitleTracks", "Languages"]),
        new("История",
            "Каждая правка владельца: что было и что стало. Пишется сама при сохранении.",
            ["Changes", "ChangeFields"])
    ];

    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Schema_document_matches_the_database()
    {
        var path = DocumentPath();
        var expected = BuildDocument();

        if (Environment.GetEnvironmentVariable("OBB_UPDATE_SCHEMA") == "1")
            File.WriteAllText(path, expected);

        Assert.True(expected == File.ReadAllText(path).ReplaceLineEndings("\n"),
            "docs/schema.md отстал от базы. Запустите тесты с OBB_UPDATE_SCHEMA=1.");
    }

    private static string DocumentPath([CallerFilePath] string thisFile = "") =>
        Path.Combine(Path.GetDirectoryName(thisFile)!, "..", "docs", "schema.md");

    private string BuildDocument()
    {
        using var db = _db.New();
        var tables = db.GetService<IDesignTimeModel>().Model.GetRelationalModel().Tables
            .ToDictionary(t => t.Name);

        // Новая таблица должна попасть в один из разделов.
        Assert.Equal(tables.Keys.Order(), Sections.SelectMany(s => s.Tables).Order());

        var text = new StringBuilder();
        text.Append("# Схемы базы\n\n");
        text.Append("Файл строится из кода, вручную его не правят: см. `OBB.Tests/SchemaDocTests.cs`.\n\n");
        text.Append($"Таблиц: {tables.Count}. ");
        text.Append("PK — ключ строки, FK — ссылка на другую таблицу, «необязательно» — поле может быть пустым.\n\n");

        text.Append("## Всё вместе\n\n```mermaid\nerDiagram\n");
        foreach (var name in Sections.SelectMany(s => s.Tables))
            AppendRelations(text, tables[name], withColumns: false);
        text.Append("```\n");

        foreach (var section in Sections)
        {
            text.Append($"\n## {section.Title}\n\n{section.Text}\n\n```mermaid\nerDiagram\n");
            foreach (var name in section.Tables)
                AppendTable(text, tables[name], ColumnOrder(db, name));
            foreach (var name in section.Tables)
                AppendRelations(text, tables[name], withColumns: true);
            text.Append("```\n");
        }

        return text.ToString();
    }

    private static List<string> ColumnOrder(DbContext db, string table) =>
        db.Database.SqlQueryRaw<string>("SELECT name AS Value FROM pragma_table_info({0})", table).ToList();

    private static void AppendTable(StringBuilder text, ITable table, List<string> columns)
    {
        text.Append($"  {table.Name} {{\n");
        foreach (var column in columns.Select(name => table.FindColumn(name)!))
        {
            var keys = new List<string>();
            if (table.PrimaryKey!.Columns.Contains(column))
                keys.Add("PK");
            if (table.ForeignKeyConstraints.Any(k => k.Columns.Contains(column)))
                keys.Add("FK");

            text.Append($"    {TypeName(column)} {column.Name}");
            if (keys.Count > 0)
                text.Append(' ').AppendJoin(", ", keys);
            if (column.IsNullable)
                text.Append(" \"необязательно\"");
            text.Append('\n');
        }

        text.Append("  }\n");
    }

    private static void AppendRelations(StringBuilder text, ITable table, bool withColumns)
    {
        var relations = table.ForeignKeyConstraints
            .Select(key =>
            {
                var parent = key.Columns.Any(c => c.IsNullable) ? "|o" : "||";
                var child = table.UniqueConstraints.Any(u => u.Columns.All(key.Columns.Contains)) ? "o|" : "o{";
                var label = withColumns ? string.Join(", ", key.Columns.Select(c => c.Name)) : " ";
                return $"  {key.PrincipalTable.Name} {parent}--{child} {table.Name} : \"{label}\"\n";
            })
            .Distinct()
            .Order(StringComparer.Ordinal);

        foreach (var relation in relations)
            text.Append(relation);
    }

    private static string TypeName(IColumn column)
    {
        var type = column.PropertyMappings.First().Property.ClrType;
        type = Nullable.GetUnderlyingType(type) ?? type;

        return type switch
        {
            { IsEnum: true } => "word",
            _ when type == typeof(Guid) => "guid",
            _ when type == typeof(string) => "text",
            _ when type == typeof(bool) => "bool",
            _ when type == typeof(DateOnly) => "date",
            _ when type == typeof(DateTime) => "datetime",
            _ => "number"
        };
    }
}
