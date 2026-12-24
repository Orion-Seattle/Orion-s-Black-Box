using OBB.Core;
using OBB.Core.Modules.Films;

namespace OBB.Tests.Infrastructure;

internal static class Make
{
    public static Item Item(string kind, string russian, string original, int year = 1980) =>
        new(kind, new PartialDate(year),
            new TitleText(russian, IsRussian: true),
            new TitleText(original, IsOriginal: true));

    public static Film Film(string russian = "Нечто", string original = "The Thing", int year = 1982) =>
        new() { Item = Item(OBB.Core.Modules.Films.Film.KindKey, russian, original, year) };

    public static Copy Copy(Item item, CopyClass? copyClass = null) =>
        new() { Item = item, Class = copyClass };

    public static CopyPart Part(Copy copy, int position = 1) =>
        new() { Copy = copy, Position = position, Layout = PartLayout.File };

    public static Disk Disk(int number = 1, string twin = "A") =>
        new() { Number = number, Twin = twin };

    public static StoredFile StoredFile(CopyPart part, Disk disk, string path = @"Films\thing.mkv") =>
        new() { CopyPart = part, Disk = disk, RelativePath = path };

    public static Ticket Ticket(Item item, Copy? copy = null) =>
        new() { Item = item, Copy = copy, Watched = new PartialDate(2025) };
}
