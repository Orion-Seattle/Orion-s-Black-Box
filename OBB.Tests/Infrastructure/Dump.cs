using Microsoft.EntityFrameworkCore;

namespace OBB.Tests.Infrastructure;

/// <summary>Всё содержимое базы строками, мимо фильтров и модели: чтобы сравнить «до» и «после».</summary>
internal static class Dump
{
    public static List<string> Of(DbContext db, params string[] except)
    {
        db.Database.OpenConnection();
        var connection = db.Database.GetDbConnection();
        var tables = db.Database.SqlQueryRaw<string>(
                "SELECT name AS Value FROM sqlite_master WHERE type = 'table' " +
                "AND name NOT LIKE 'sqlite!_%' ESCAPE '!' AND name NOT LIKE '!_!_EF%' ESCAPE '!'")
            .AsEnumerable().Except(except).Order(StringComparer.Ordinal).ToList();

        var rows = new List<string>();
        foreach (var table in tables)
        {
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT * FROM \"{table}\"";
            using var reader = command.ExecuteReader();
            var found = new List<string>();
            while (reader.Read())
            {
                found.Add(table + ": " + string.Join("; ", Enumerable.Range(0, reader.FieldCount)
                    .Select(i => $"{reader.GetName(i)}={(reader.IsDBNull(i) ? "NULL" : reader.GetValue(i))}")));
            }

            rows.AddRange(found.Order(StringComparer.Ordinal));
        }

        return rows;
    }
}
