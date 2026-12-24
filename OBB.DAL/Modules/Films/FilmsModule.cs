using OBB.Core;
using OBB.Core.Modules.Films;
using OBB.Core.Modules.Video;

namespace OBB.DAL.Modules.Films;

/// <summary>Фильмы. Виды связей с людьми берёт у видеомодуля.</summary>
public class FilmsModule : IArchiveModule
{
    public IReadOnlyCollection<SubjectKind> SubjectKinds =>
    [
        new() { Key = FilmKinds.Film, NameRu = "Фильм", NameEn = "Film", IsWork = true }
    ];

    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = FilmLinks.Remake, NameRu = "Ремейк", NameEn = "Remake of",
            ReverseNameRu = "Переснято", ReverseNameEn = "Remade as"
        }
    ];

    public IReadOnlyCollection<LinkRule> LinkRules =>
    [
        Rule(VideoLinks.Director, CoreKinds.Person),
        Rule(VideoLinks.Actor, CoreKinds.Person),
        Rule(VideoLinks.Writer, CoreKinds.Person),
        Rule(VideoLinks.Composer, CoreKinds.Person),
        Rule(VideoLinks.Producer, CoreKinds.Person),
        Rule(VideoLinks.Composer, CoreKinds.Group),
        Rule(FilmLinks.Remake, FilmKinds.Film)
    ];

    private static LinkRule Rule(string linkKind, string toKind) =>
        new() { LinkKind = linkKind, FromKind = FilmKinds.Film, ToKind = toKind };
}
