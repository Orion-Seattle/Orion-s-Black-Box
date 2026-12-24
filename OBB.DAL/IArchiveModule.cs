using Microsoft.EntityFrameworkCore;
using OBB.Core;

namespace OBB.DAL;

/// <summary>
/// Модуль архива: приносит виды страниц, виды связей с правилами и, если нужно, свои таблицы.
/// Ядро о модулях не знает.
/// </summary>
public interface IArchiveModule
{
    IReadOnlyCollection<SubjectKind> SubjectKinds => [];
    IReadOnlyCollection<LinkKind> LinkKinds => [];
    IReadOnlyCollection<LinkRule> LinkRules => [];

    void Configure(ModelBuilder modelBuilder)
    {
    }
}
