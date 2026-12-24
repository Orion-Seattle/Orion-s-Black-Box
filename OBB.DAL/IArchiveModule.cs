using Microsoft.EntityFrameworkCore;
using OBB.Core;

namespace OBB.DAL;

/// <summary>
/// Модуль архива: приносит свои таблицы и строки в справочники ядра. Ядро о модулях не знает.
/// </summary>
public interface IArchiveModule
{
    IReadOnlyCollection<ItemKind> ItemKinds => [];
    IReadOnlyCollection<CreditRole> CreditRoles => [];
    IReadOnlyCollection<LinkKind> LinkKinds => [];

    void Configure(ModelBuilder modelBuilder);
}
