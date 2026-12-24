using OBB.Core;
using OBB.DAL;

namespace OBB.Tests.Toy;

internal sealed class MusicModule : IArchiveModule
{
    public const string Album = "album";
    public const string Song = "song";
    public const string Track = "track";
    public const string Performer = "performer";

    public IReadOnlyCollection<SubjectKind> SubjectKinds =>
    [
        new() { Key = Album, NameRu = "Альбом", NameEn = "Album", IsWork = true },
        new() { Key = Song, NameRu = "Песня", NameEn = "Song", IsWork = true }
    ];

    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = Track, NameRu = "Песни", NameEn = "Tracks",
            ReverseNameRu = "С альбома", ReverseNameEn = "From album"
        },
        new()
        {
            Key = Performer, NameRu = "Исполнитель", NameEn = "Performer",
            ReverseNameRu = "Исполнил", ReverseNameEn = "Performed"
        }
    ];

    public IReadOnlyCollection<LinkRule> LinkRules =>
    [
        new() { LinkKind = Track, FromKind = Album, ToKind = Song },
        new() { LinkKind = Performer, FromKind = Album, ToKind = CoreKinds.Group },
        new() { LinkKind = Performer, FromKind = Album, ToKind = CoreKinds.Person },
        new() { LinkKind = Performer, FromKind = Song, ToKind = CoreKinds.Group },
        new() { LinkKind = Performer, FromKind = Song, ToKind = CoreKinds.Person }
    ];
}
