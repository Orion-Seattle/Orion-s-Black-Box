using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;

namespace OBB.DAL.Modules.Films;

public class FilmsModule : IArchiveModule
{
    public IReadOnlyCollection<ItemKind> ItemKinds =>
    [
        new() { Key = Film.KindKey, NameRu = "Фильм", NameEn = "Film" }
    ];

    public IReadOnlyCollection<CreditRole> CreditRoles =>
    [
        new() { Key = "director", NameRu = "Режиссёр", NameEn = "Director" },
        new() { Key = "actor", NameRu = "Актёр", NameEn = "Actor" },
        new() { Key = "writer", NameRu = "Сценарист", NameEn = "Writer" },
        new() { Key = "composer", NameRu = "Композитор", NameEn = "Composer" },
        new() { Key = "producer", NameRu = "Продюсер", NameEn = "Producer" }
    ];

    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = "adaptation", NameRu = "Экранизация", NameEn = "Adaptation of",
            ReverseNameRu = "Экранизировано", ReverseNameEn = "Adapted as"
        },
        new()
        {
            Key = "remake", NameRu = "Ремейк", NameEn = "Remake of",
            ReverseNameRu = "Переснято", ReverseNameEn = "Remade as"
        }
    ];

    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new FilmConfiguration());
        modelBuilder.HasItemOfKind<Film>(Film.KindKey, f => f.Item);
    }
}
