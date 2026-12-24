using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.DAL;

namespace OBB.Tests.Toy;

/// <summary>Сериалы: своих таблиц нет. Актёр берётся у видеомодуля, поэтому он должен быть подключён.</summary>
internal sealed class SeriesModule : IArchiveModule
{
    public const string Series = "series";
    public const string Season = "season";
    public const string Episode = "episode";
    public const string HasSeason = "has_season";
    public const string HasEpisode = "has_episode";

    public IReadOnlyCollection<SubjectKind> SubjectKinds =>
    [
        new() { Key = Series, NameRu = "Сериал", NameEn = "Series", IsWork = true },
        new() { Key = Season, NameRu = "Сезон", NameEn = "Season", IsWork = true },
        new() { Key = Episode, NameRu = "Серия", NameEn = "Episode", IsWork = true }
    ];

    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = HasSeason, NameRu = "Сезоны", NameEn = "Seasons",
            ReverseNameRu = "Сезон сериала", ReverseNameEn = "Season of"
        },
        new()
        {
            Key = HasEpisode, NameRu = "Серии", NameEn = "Episodes",
            ReverseNameRu = "Серия сезона", ReverseNameEn = "Episode of"
        }
    ];

    public IReadOnlyCollection<LinkRule> LinkRules =>
    [
        new() { LinkKind = HasSeason, FromKind = Series, ToKind = Season },
        new() { LinkKind = HasEpisode, FromKind = Season, ToKind = Episode },
        new() { LinkKind = VideoLinks.Actor, FromKind = Series, ToKind = CoreKinds.Person }
    ];
}
