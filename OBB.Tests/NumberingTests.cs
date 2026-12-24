using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class NumberingTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private int AddNumberedFilm(string title)
    {
        using var db = _db.New();
        var film = Make.Film(title, title + " original");
        film.Item.CollectionNumber = new CollectionNumber();
        db.Add(film);
        db.SaveChanges();
        return film.ItemId;
    }

    private int NumberOf(int itemId)
    {
        using var db = _db.New();
        return db.CollectionNumbers.Single(n => n.ItemId == itemId).Number;
    }

    private void DeleteItem(int itemId)
    {
        using var db = _db.New();
        db.Remove(db.Items.Single(i => i.Id == itemId));
        db.SaveChanges();
    }

    [Fact]
    public void Two_items_cannot_hold_the_same_number()
    {
        var first = AddNumberedFilm("Первый");
        using var db = _db.New();
        var second = Make.Film("Второй", "Second");
        second.Item.CollectionNumber = new CollectionNumber { Number = NumberOf(first) };
        db.Add(second);

        Rejected.OnSave(db, Rejected.Unique("CollectionNumbers.Number"));
    }

    [Fact]
    public void One_item_cannot_hold_two_numbers()
    {
        var item = AddNumberedFilm("Первый");
        using var db = _db.New();
        db.Add(new CollectionNumber { ItemId = item });

        Rejected.OnSave(db, Rejected.Unique("CollectionNumbers.ItemId"));
    }

    [Fact]
    public void Number_of_a_deleted_item_stays_and_is_never_issued_again()
    {
        var first = AddNumberedFilm("Первый");
        var number = NumberOf(first);

        DeleteItem(first);
        var next = NumberOf(AddNumberedFilm("Второй"));

        using var db = _db.New();
        Assert.Null(db.CollectionNumbers.Single(n => n.Number == number).ItemId);
        Assert.True(next > number);
    }

    [Fact]
    public void Deleting_the_highest_numbered_item_does_not_free_its_number()
    {
        AddNumberedFilm("Первый");
        var last = AddNumberedFilm("Второй");
        var highest = NumberOf(last);

        DeleteItem(last);
        var next = NumberOf(AddNumberedFilm("Третий"));

        using var db = _db.New();
        Assert.Equal(highest + 1, next);
        Assert.Null(db.CollectionNumbers.Single(n => n.Number == highest).ItemId);
        Assert.Equal(3, db.CollectionNumbers.Count());
    }

    [Fact]
    public void Several_wanted_items_are_saved_without_numbers()
    {
        using (var db = _db.New())
        {
            db.AddRange(Make.Film("Первый", "First"), Make.Film("Второй", "Second"));
            db.SaveChanges();
        }

        using var check = _db.New();
        var items = check.Items.Include(i => i.CollectionNumber).ToList();
        Assert.Equal(2, items.Count);
        Assert.All(items, i => Assert.Null(i.CollectionNumber));
        Assert.Empty(check.CollectionNumbers);
    }
}
