using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class CopyAndDiskTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    /// <summary>Фильм с номером, причиной, одной копией и одним билетом.</summary>
    private (int ItemId, int CopyId, int Number) AddCollectedFilm(bool ticketOnCopy)
    {
        using var db = _db.New();
        var film = Make.Film();
        film.Item.WhyHere = "Лучший холод в кино";
        film.Item.CollectionNumber = new CollectionNumber();
        var copy = Make.Copy(film.Item, CopyClass.Standard);
        db.AddRange(film, copy, Make.Ticket(film.Item, ticketOnCopy ? copy : null));
        db.SaveChanges();
        return (film.ItemId, copy.Id, film.Item.CollectionNumber.Number);
    }

    private Item Load(int itemId)
    {
        using var db = _db.New();
        return db.Items
            .Include(i => i.CollectionNumber)
            .Include(i => i.Copies)
            .Include(i => i.Tickets)
            .Single(i => i.Id == itemId);
    }

    [Fact]
    public void Adding_a_better_copy_keeps_number_tickets_and_why_here()
    {
        var (itemId, oldCopyId, number) = AddCollectedFilm(ticketOnCopy: true);

        using (var db = _db.New())
        {
            db.Add(Make.Copy(db.Items.Single(i => i.Id == itemId), CopyClass.MasterGrade));
            db.SaveChanges();
        }

        var item = Load(itemId);
        Assert.Equal(2, item.Copies.Count);
        Assert.Equal(number, item.CollectionNumber!.Number);
        Assert.Equal("Лучший холод в кино", item.WhyHere);
        Assert.Equal(oldCopyId, Assert.Single(item.Tickets).CopyId);
    }

    [Fact]
    public void Replacing_a_copy_keeps_number_tickets_and_why_here()
    {
        var (itemId, oldCopyId, number) = AddCollectedFilm(ticketOnCopy: false);
        var ticketId = Assert.Single(Load(itemId).Tickets).Id;

        using (var db = _db.New())
        {
            db.Add(Make.Copy(db.Items.Single(i => i.Id == itemId), CopyClass.MasterGrade));
            db.Remove(db.Copies.Single(c => c.Id == oldCopyId));
            db.SaveChanges();
        }

        var item = Load(itemId);
        Assert.Equal(CopyClass.MasterGrade, Assert.Single(item.Copies).Class);
        Assert.Equal(number, item.CollectionNumber!.Number);
        Assert.Equal("Лучший холод в кино", item.WhyHere);
        Assert.Equal(ticketId, Assert.Single(item.Tickets).Id);
    }

    /// <summary>Одна часть на диске 001-A.</summary>
    private (int PartId, int DiskId) AddStoredPart()
    {
        using var db = _db.New();
        var film = Make.Film();
        var part = Make.Part(Make.Copy(film.Item));
        var disk = Make.Disk(1, "A");
        db.AddRange(film, Make.StoredFile(part, disk));
        db.SaveChanges();
        return (part.Id, disk.Id);
    }

    [Fact]
    public void One_part_lies_on_both_twin_disks()
    {
        var (partId, _) = AddStoredPart();

        using (var db = _db.New())
        {
            db.Add(Make.StoredFile(db.CopyParts.Single(p => p.Id == partId), Make.Disk(1, "B")));
            db.SaveChanges();
        }

        using var check = _db.New();
        var files = check.Files.Include(f => f.Disk).Where(f => f.CopyPartId == partId).ToList();
        Assert.Equal(["A", "B"], files.Select(f => f.Disk.Twin).Order());
        Assert.All(files, f => Assert.Equal(1, f.Disk.Number));
    }

    [Fact]
    public void Same_part_cannot_be_twice_on_one_disk()
    {
        var (partId, diskId) = AddStoredPart();
        using var db = _db.New();
        db.Add(new StoredFile { CopyPartId = partId, DiskId = diskId, RelativePath = "other.mkv" });

        Rejected.OnSave(db, Rejected.Unique("Files.CopyPartId", "Files.DiskId"));
    }

    [Fact]
    public void Disk_number_and_twin_are_unique_together()
    {
        AddStoredPart();
        using var db = _db.New();
        db.Add(Make.Disk(1, "A"));

        Rejected.OnSave(db, Rejected.Unique("Disks.Number", "Disks.Twin"));
    }
}
