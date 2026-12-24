using OBB.Core;
using OBB.DAL;

namespace OBB.Tests.Toy;

/// <summary>Аудиокнига — отдельная страница, а не копия книги. Ссылается на вид из модуля книг.</summary>
internal sealed class AudiobookModule : IArchiveModule
{
    public const string Audiobook = "audiobook";
    public const string Narrator = "narrator";
    public const string RecordingOf = "recording_of";

    public IReadOnlyCollection<SubjectKind> SubjectKinds =>
    [
        new() { Key = Audiobook, NameRu = "Аудиокнига", NameEn = "Audiobook", IsWork = true }
    ];

    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = Narrator, NameRu = "Читает", NameEn = "Narrated by",
            ReverseNameRu = "Прочитал", ReverseNameEn = "Narrated"
        },
        new()
        {
            Key = RecordingOf, NameRu = "Запись книги", NameEn = "Recording of",
            ReverseNameRu = "Аудиокнига", ReverseNameEn = "Audiobook"
        }
    ];

    public IReadOnlyCollection<LinkRule> LinkRules =>
    [
        new() { LinkKind = Narrator, FromKind = Audiobook, ToKind = CoreKinds.Person },
        new() { LinkKind = RecordingOf, FromKind = Audiobook, ToKind = Book.KindKey }
    ];
}
