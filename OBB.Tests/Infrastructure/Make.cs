using OBB.Core;
using OBB.Core.Modules.Films;

namespace OBB.Tests.Infrastructure;

internal static class Make
{
    public static Subject Page(string kind, string russian, string? original = null) =>
        original is null
            ? new(kind, new TitleText(russian, IsRussian: true))
            : new(kind, new TitleText(russian, IsRussian: true), new TitleText(original, IsOriginal: true));

    public static Subject Film(string russian = "Нечто", string? original = "The Thing") =>
        Page(FilmKinds.Film, russian, original);

    public static Subject Person(string russian = "Курт Рассел", string? original = "Kurt Russell") =>
        Page(CoreKinds.Person, russian, original);

    public static Work Work(Subject subject, int year = 1982) => new(subject, new PartialDate(year));

    public static Copy Copy(Work work, CopyClass? copyClass = null) => new() { Work = work, Class = copyClass };

    public static CopyPart Part(Copy copy, int position = 1) =>
        new() { Copy = copy, Position = position, Layout = PartLayout.File };

    public static Disk Disk(string name = "001") => new() { Name = name };

    public static StoredFile StoredFile(CopyPart part, Disk disk, string path = @"Films\thing.mkv") =>
        new() { CopyPart = part, Disk = disk, RelativePath = path };
}
