using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class TicketAndDeletionTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    /// <summary>Фильм с копией, частью, файлом на диске и, по желанию, билетом на эту копию.</summary>
    private (int ItemId, int CopyId) AddStoredFilm(bool withTicket)
    {
        using var db = _db.New();
        var film = Make.Film();
        var copy = Make.Copy(film.Item);
        db.AddRange(film, Make.StoredFile(Make.Part(copy), Make.Disk()));
        if (withTicket)
            db.Add(Make.Ticket(film.Item, copy));
        db.SaveChanges();
        return (film.ItemId, copy.Id);
    }

    private void AssertNothingLost(int copyId)
    {
        using var db = _db.New();
        Assert.Single(db.Items);
        Assert.Single(db.Films);
        Assert.Equal(2, db.ItemTitles.Count());
        Assert.Single(db.Copies);
        Assert.Single(db.CopyParts);
        Assert.Single(db.Files);
        Assert.Equal(copyId, Assert.Single(db.Tickets).CopyId);
    }

    [Fact]
    public void Ticket_cannot_point_to_a_copy_of_another_item()
    {
        var (_, foreignCopyId) = AddStoredFilm(withTicket: false);
        using var db = _db.New();
        var other = Make.Film("Чужой", "Alien");
        db.Add(other);
        db.SaveChanges();
        db.Add(new Ticket { ItemId = other.ItemId, CopyId = foreignCopyId, Watched = new PartialDate(2025) });

        Rejected.OnSave(db, Rejected.ForeignKey);
    }

    [Fact]
    public void Ticket_keeps_year_only_companions_and_no_copy()
    {
        using (var db = _db.New())
        {
            var film = Make.Film();
            var ticket = new Ticket { Item = film.Item, Watched = new PartialDate(1995), Rating = 10 };
            db.AddRange(film,
                new TicketCompanion { Ticket = ticket, Companion = new Companion { Name = "Отец" } },
                new TicketCompanion { Ticket = ticket, Companion = new Companion { Name = "Брат" } });
            db.SaveChanges();
        }

        using var check = _db.New();
        var saved = check.Tickets.Include(t => t.Companions).ThenInclude(c => c.Companion).Single();
        Assert.Null(saved.CopyId);
        Assert.Equal(new PartialDate(1995), saved.Watched);
        Assert.Equal(["Брат", "Отец"], saved.Companions.Select(c => c.Companion.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Item_with_tickets_cannot_be_deleted()
    {
        var (itemId, copyId) = AddStoredFilm(withTicket: true);

        using (var db = _db.New())
        {
            db.Remove(db.Items.Single(i => i.Id == itemId));
            Rejected.OnSave(db, Rejected.ForeignKey);
        }

        AssertNothingLost(copyId);
    }

    [Fact]
    public void Item_with_loaded_tickets_cannot_be_deleted()
    {
        var (itemId, copyId) = AddStoredFilm(withTicket: true);

        using (var db = _db.New())
        {
            var item = db.Items.Include(i => i.Tickets).Single(i => i.Id == itemId);
            // Отказывает сам EF, ещё до запроса к базе: связь билета с вещью обязательна.
            var error = Assert.Throws<InvalidOperationException>(() =>
            {
                db.Remove(item);
                db.SaveChanges();
            });
            Assert.Contains("'Item' and 'Ticket'", error.Message);
        }

        AssertNothingLost(copyId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Copy_with_a_ticket_cannot_be_deleted(bool ticketLoaded)
    {
        var (_, copyId) = AddStoredFilm(withTicket: true);

        using (var db = _db.New())
        {
            var ticket = ticketLoaded ? db.Tickets.Single() : null;
            db.Remove(db.Copies.Single(c => c.Id == copyId));

            Rejected.OnSave(db, Rejected.ForeignKey);
            if (ticket is not null)
                Assert.Equal(copyId, ticket.CopyId);
        }

        AssertNothingLost(copyId);
    }

    [Fact]
    public void Deleting_an_item_without_tickets_removes_everything_of_it()
    {
        var (itemId, _) = AddStoredFilm(withTicket: false);
        int otherId;
        using (var db = _db.New())
        {
            var other = Make.Film("Чужой", "Alien");
            db.AddRange(other,
                new ItemLink { FromItemId = itemId, ToItem = other.Item, Kind = "atmosphere" },
                new ItemLink { FromItem = other.Item, ToItemId = itemId, Kind = "inspired" });
            db.SaveChanges();
            otherId = other.ItemId;
        }

        using (var db = _db.New())
        {
            db.Remove(db.Items.Single(i => i.Id == itemId));
            db.SaveChanges();
        }

        using var check = _db.New();
        Assert.Equal(otherId, Assert.Single(check.Items).Id);
        Assert.Equal(otherId, Assert.Single(check.Set<Film>()).ItemId);
        Assert.All(check.ItemTitles, t => Assert.Equal(otherId, t.ItemId));
        Assert.Equal(2, check.ItemTitles.Count());
        Assert.Empty(check.ItemLinks);
        Assert.Empty(check.Copies);
        Assert.Empty(check.CopyParts);
        Assert.Empty(check.Files);
        Assert.Single(check.Disks);
    }
}
