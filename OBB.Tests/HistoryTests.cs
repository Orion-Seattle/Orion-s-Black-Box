using System.Globalization;
using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
using OBB.Core.Modules.Video;
using OBB.DAL;
using OBB.Tests.Infrastructure;
using OBB.Tests.Toy;

namespace OBB.Tests;

public sealed class HistoryTests : IDisposable
{
    private static readonly string[] Trash = [ModelBuilderExtensions.TrashFilter];

    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private void Save(params object[] entities)
    {
        using var db = _db.New();
        db.AddRange(entities);
        db.SaveChanges();
    }

    private void Edit(Action<ObbDbContext> edit)
    {
        using var db = _db.New();
        edit(db);
        db.SaveChanges();
    }

    private static Subject Find(ObbDbContext db, Guid id) =>
        db.Subjects.IgnoreQueryFilters(Trash).Include(s => s.Titles).Single(s => s.Id == id);

    /// <summary>Только сама страница: тогда отмена удаления не оставляет удалёнными названия.</summary>
    private static Subject Bare(ObbDbContext db, Guid id) =>
        db.Subjects.IgnoreQueryFilters(Trash).Single(s => s.Id == id);

    private List<Change> All()
    {
        using var db = _db.New();
        return db.Changes.Include(c => c.Fields).AsNoTracking().ToList();
    }

    /// <summary>Записи, появившиеся от этого действия.</summary>
    private List<Change> Written(Action action)
    {
        var old = All().Select(c => c.Id).ToHashSet();
        action();
        return All().Where(c => !old.Contains(c.Id)).ToList();
    }

    private List<Change> Written(Action<ObbDbContext> edit) => Written(() => Edit(edit));

    /// <summary>История страницы, как она видна на ней самой.</summary>
    private List<Change> HistoryOf(Guid page) =>
        All().Where(c => c.SubjectId == page || c.OtherSubjectId == page).ToList();

    private static (string, string?, string?)[] Fields(Change change) =>
        change.Fields.OrderBy(f => f.Name, StringComparer.Ordinal)
            .Select(f => (f.Name, f.OldValue, f.NewValue)).ToArray();

    private static (Subject Film, Subject Actor) FilmAndActor() => (Make.Film(), Make.Person());

    [Fact]
    public void New_page_with_all_its_rows_gives_one_record()
    {
        var film = Make.Film();
        var work = Make.Work(film);
        var part = Make.Part(Make.Copy(work));

        var change = Assert.Single(Written(() => Save(
            new Image { Subject = film, RelativePath = "thing.jpg" },
            new PartContent { CopyPart = part, Work = work, Position = 1 },
            Make.StoredFile(part, Make.Disk()),
            new Impression { Subject = film, Text = "Холод" })));

        Assert.Equal(
            (ChangeAction.Created, film.Id, (Guid?)null, "Subjects", film.Id),
            (change.Action, change.SubjectId, change.OtherSubjectId, change.TableName, change.RowId));
        Assert.Empty(change.Fields);
    }

    [Fact]
    public void New_pages_linked_together_give_one_record_each()
    {
        var (film, actor) = FilmAndActor();
        var cast = new Link(film, actor, VideoLinks.Actor);

        var written = Written(() => Save(new CastRole(cast, "Макриди"), new Person(actor)));

        Assert.Equal(new[] { film.Id, actor.Id }.Order(), written.Select(c => c.SubjectId).Order());
        Assert.All(written, c => Assert.Equal((ChangeAction.Created, "Subjects"), (c.Action, c.TableName)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Link_of_a_new_page_to_an_existing_one_is_seen_from_the_existing_one(bool newIsFrom)
    {
        var (film, actor) = FilmAndActor();
        Save(newIsFrom ? actor : film);
        var old = newIsFrom ? actor : film;

        Edit(db =>
        {
            var existing = Find(db, old.Id);
            db.Add(newIsFrom
                ? new Link(film, existing, VideoLinks.Actor)
                : new Link(existing, actor, VideoLinks.Actor));
        });

        Assert.Contains(HistoryOf(old.Id), c => c.TableName == "Links" && c.Action == ChangeAction.Created);
    }

    [Fact]
    public void Each_row_added_later_gives_its_own_record()
    {
        var (film, actor) = FilmAndActor();
        Save(film, actor);

        void Added(string table, Guid? other, Action<ObbDbContext> add)
        {
            var change = Assert.Single(Written(add));
            Assert.Equal((ChangeAction.Created, film.Id, other, table),
                (change.Action, change.SubjectId, change.OtherSubjectId, change.TableName));
            Assert.Empty(change.Fields);
        }

        Added("Titles", null, db => db.Add(new Title { SubjectId = film.Id, Position = 3, Text = "Оно" }));
        Added("Images", null, db => db.Add(new Image { SubjectId = film.Id, RelativePath = "thing.jpg" }));
        Added("Impressions", null, db => db.Add(new Impression { SubjectId = film.Id, Text = "Холод" }));
        Added("Links", actor.Id, db => db.Add(new Link(Find(db, film.Id), Find(db, actor.Id), VideoLinks.Actor)));
        Added("CastRoles", actor.Id, db => db.Add(new CastRole(db.Links.Single(), "Макриди")));
        Added("Works", null, db => db.Add(Make.Work(Find(db, film.Id))));
        Added("Copies", null, db => db.Add(Make.Copy(db.Works.Single())));
    }

    [Fact]
    public void Person_row_added_later_gives_a_record()
    {
        var actor = Make.Person();
        Save(actor);

        var change = Assert.Single(Written(db => db.Add(new Person(Find(db, actor.Id)))));

        Assert.Equal((ChangeAction.Created, actor.Id, "People"), (change.Action, change.SubjectId, change.TableName));
    }

    [Fact]
    public void Update_keeps_old_and_new_of_changed_fields_only()
    {
        var film = Make.Film();
        Save(film);

        var change = Assert.Single(Written(db => Find(db, film.Id).Description = "Антарктида"));

        Assert.Equal((ChangeAction.Updated, "Subjects", film.Id), (change.Action, change.TableName, change.RowId));
        Assert.Equal([("Description", null, "Антарктида")], Fields(change));
    }

    [Fact]
    public void Saving_without_changes_writes_nothing()
    {
        var film = Make.Film();
        Save(film);

        Assert.Empty(Written(db =>
        {
            var page = Find(db, film.Id);
            page.Description = page.Description;
            page.Restore();
        }));
    }

    [Fact]
    public void Same_titles_write_nothing()
    {
        var film = Make.Film();
        Save(film);

        Assert.Empty(Written(db => Find(db, film.Id).SetTitles(
            new TitleText("Нечто", IsRussian: true), new TitleText(" The Thing ", IsOriginal: true))));
    }

    [Fact]
    public void Changed_titles_are_written()
    {
        var film = Make.Film();
        Save(film);

        var written = Written(db => Find(db, film.Id).SetTitles(new TitleText("Нечто из иного мира", IsRussian: true)));

        Assert.All(written, c => Assert.Equal((film.Id, "Titles"), (c.SubjectId, c.TableName)));
        Assert.Equal(["Created", "Deleted", "Deleted"], written.Select(c => c.Action.ToString()).Order());
        Assert.Equal(["The Thing", "Нечто"], written.Where(c => c.Action == ChangeAction.Deleted)
            .Select(c => c.Fields.Single(f => f.Name == "Text").OldValue!).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Partial_dates_are_written_as_text()
    {
        var actor = Make.Person();
        Save(new Person(actor));

        (string, string?, string?)[] Set(PartialDate? born) =>
            Fields(Assert.Single(Written(db => db.People.Single().Born = born)));

        Assert.Equal([("Born", null, "1951")], Set(new PartialDate(1951)));
        Assert.Equal([("Born", "1951", "1951-03-17")], Set(new PartialDate(1951, 3, 17)));
        Assert.Equal([("Born", "1951-03-17", "1951-03")], Set(new PartialDate(1951, 3)));
        Assert.Equal([("Born", "1951-03", null)], Set(null));
    }

    [Fact]
    public void Enum_is_written_as_a_word()
    {
        var film = Make.Film();
        Save(Make.Copy(Make.Work(film)));

        var change = Assert.Single(Written(db => db.Copies.Single().Class = CopyClass.UltraFidelity));

        Assert.Equal([("Class", null, "UltraFidelity")], Fields(change));
    }

    [Fact]
    public void Deleted_link_can_be_rebuilt_from_its_record()
    {
        var (film, actor) = FilmAndActor();
        var link = new Link(film, actor, VideoLinks.Actor)
        {
            Position = 2, Strength = 4, Note = "Без него нет фильма",
            Started = new PartialDate(1981), Ended = new PartialDate(1982, 6, 25)
        };
        Save(link);
        List<string> before;
        using (var db = _db.New())
            before = LinkRows(db);

        var change = Assert.Single(Written(db => db.Remove(db.Links.Single())));

        Assert.Equal((ChangeAction.Deleted, link.Id, film.Id, (Guid?)actor.Id),
            (change.Action, change.RowId, change.SubjectId, change.OtherSubjectId));
        Assert.All(change.Fields, f => Assert.Null(f.NewValue));
        var old = change.Fields.ToDictionary(f => f.Name, f => f.OldValue!);

        static int Number(string text) => int.Parse(text, CultureInfo.InvariantCulture);
        static PartialDate Date(string text)
        {
            var parts = text.Split('-').Select(Number).ToArray();
            return new(parts[0], parts.Length > 1 ? parts[1] : null, parts.Length > 2 ? parts[2] : null);
        }

        Edit(db => db.Add(new Link(
            Find(db, Guid.Parse(old["FromId"])), Find(db, Guid.Parse(old["ToId"])), old["Kind"])
        {
            Position = Number(old["Position"]), Strength = Number(old["Strength"]), Note = old["Note"],
            Started = Date(old["Started"]), Ended = Date(old["Ended"])
        }));

        using var check = _db.New();
        Assert.Equal(before, LinkRows(check));

        // Всё, кроме нового ключа самой связи.
        static List<string> LinkRows(ObbDbContext db) =>
            db.Links.AsNoTracking().AsEnumerable()
                .Select(l => $"{l.FromId} {l.FromKind} {l.ToId} {l.ToKind} {l.Kind} {l.Position} {l.Strength} " +
                             $"{l.Note} {l.Started} {l.Ended}")
                .ToList();
    }

    [Fact]
    public void Link_and_role_changes_are_seen_from_both_pages()
    {
        var (film, actor) = FilmAndActor();
        Save(new CastRole(new Link(film, actor, VideoLinks.Actor), "Макриди"));

        var written = Written(db =>
        {
            db.Links.Single().Note = "Пилот вертолёта";
            db.CastRoles.Single().CharacterName = "Р. Дж. Макриди";
        });

        Assert.Equal(["CastRoles", "Links"], written.Select(c => c.TableName).Order());
        Assert.All(written, c => Assert.Equal((ChangeAction.Updated, film.Id, (Guid?)actor.Id),
            (c.Action, c.SubjectId, c.OtherSubjectId)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Deleting_a_link_records_its_roles(bool loaded)
    {
        var (film, actor) = FilmAndActor();
        var link = new Link(film, actor, VideoLinks.Actor);
        Save(new CastRole(link, "Макриди"), new CastRole(link, "Двойник"));

        var written = Written(db =>
        {
            if (loaded)
                db.CastRoles.Load();
            db.Remove(db.Links.Single());
        });

        Assert.Equal(["CastRoles", "CastRoles", "Links"], written.Select(c => c.TableName).Order());
        Assert.All(written, c => Assert.Equal((ChangeAction.Deleted, film.Id, (Guid?)actor.Id),
            (c.Action, c.SubjectId, c.OtherSubjectId)));
        Assert.Equal(["Двойник", "Макриди"], written.Where(c => c.TableName == "CastRoles")
            .Select(c => c.Fields.Single(f => f.Name == "CharacterName").OldValue!).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Deleting_a_copy_is_recorded(bool wholeWork)
    {
        var film = Make.Film();
        var copy = Make.Copy(Make.Work(film), CopyClass.MasterGrade);
        Save(Make.Part(copy));

        var written = Written(db => db.Remove(wholeWork ? db.Works.Single() : db.Copies.Single()));

        string[] tables = wholeWork ? ["Copies", "Works"] : ["Copies"];
        Assert.Equal(tables, written.Select(c => c.TableName).Order());
        Assert.All(written, c => Assert.Equal((ChangeAction.Deleted, film.Id), (c.Action, c.SubjectId)));
        Assert.Contains(("Class", "MasterGrade", null), Fields(written.Single(c => c.TableName == "Copies")));
    }

    [Fact]
    public void Trash_and_restore_are_actions_of_their_own()
    {
        var film = Make.Film();
        Save(film);

        var trashed = Assert.Single(Written(db => Find(db, film.Id).MoveToTrash()));
        var restored = Assert.Single(Written(db => Find(db, film.Id).Restore()));

        Assert.Equal((ChangeAction.Trashed, film.Id), (trashed.Action, trashed.SubjectId));
        Assert.Equal((ChangeAction.Restored, film.Id), (restored.Action, restored.SubjectId));
    }

    [Fact]
    public void Fields_changed_together_with_trash_and_restore_are_recorded()
    {
        var film = Make.Film();
        Save(film);

        var trashed = Assert.Single(Written(db =>
        {
            var page = Find(db, film.Id);
            page.MoveToTrash();
            page.Description = "Убрано";
        }));
        var restored = Assert.Single(Written(db =>
        {
            var page = Find(db, film.Id);
            page.Restore();
            page.Description = "Вернул";
        }));

        Assert.Equal(ChangeAction.Trashed, trashed.Action);
        Assert.Equal([("Description", null, "Убрано")], Fields(trashed));
        Assert.Equal(ChangeAction.Restored, restored.Action);
        Assert.Equal([("Description", "Убрано", "Вернул")], Fields(restored));
    }

    [Fact]
    public void Records_of_one_save_share_the_time_and_the_latest_is_the_last_change()
    {
        var (film, actor) = FilmAndActor();
        var start = DateTime.UtcNow;
        Save(film, actor);

        var first = Written(db =>
        {
            Find(db, film.Id).Description = "Антарктида";
            db.Add(new Impression { SubjectId = film.Id, Text = "Холод" });
            db.Add(new Link(Find(db, film.Id), Find(db, actor.Id), VideoLinks.Actor));
        });
        Assert.Equal(3, first.Count);
        var firstTime = Assert.Single(first.Select(c => c.ChangedAt).Distinct());

        Thread.Sleep(20);
        var second = Assert.Single(Written(db => db.Links.Single().Note = "Пилот"));

        Assert.True(firstTime >= start);
        Assert.True(second.ChangedAt > firstTime);
        // «Изменено» у обеих страниц связи.
        Assert.Equal(second.ChangedAt, HistoryOf(film.Id).Max(c => c.ChangedAt));
        Assert.Equal(second.ChangedAt, HistoryOf(actor.Id).Max(c => c.ChangedAt));
    }

    [Fact]
    public void Technical_tables_write_nothing()
    {
        var copy = Make.Copy(Make.Work(Make.Film()));
        Save(copy);

        Assert.Empty(Written(db =>
        {
            var part = Make.Part(db.Copies.Include(c => c.Work).Single());
            var video = new VideoPart { CopyPart = part, Width = 1920, Height = 1080, DurationSeconds = 6500 };
            db.AddRange(
                new FileCheck
                {
                    File = Make.StoredFile(part, Make.Disk()), CheckedAt = DateTime.UtcNow, Result = FileCheckResult.Ok
                },
                new AudioTrack { VideoPart = video, Position = 1, Codec = AudioCodec.Ac3, Channels = "5.1" },
                new SubtitleTrack { VideoPart = video, Position = 1, Format = SubtitleFormat.Srt });
        }));

        Assert.Empty(Written(db =>
        {
            db.CopyParts.Single().SizeBytes = 1;
            db.VideoParts.Single().Width = 3840;
            db.AudioTracks.Single().Channels = "7.1";
            db.SubtitleTracks.Single().IsForced = true;
            db.Files.Single().RelativePath = "other.mkv";
            db.FileChecks.Single().Result = FileCheckResult.Missing;
            db.Disks.Single().Name = "002";
        }));

        Assert.Empty(Written(db => db.Remove(db.CopyParts.Single())));
        Assert.Empty(Written(db => db.Remove(db.Disks.Single())));
    }

    [Fact]
    public async Task Async_save_records_changes()
    {
        var token = TestContext.Current.CancellationToken;
        var film = Make.Film();
        await using (var db = _db.New())
        {
            db.Add(film);
            await db.SaveChangesAsync(token);
            film.Description = "Антарктида";
            await db.SaveChangesAsync(token);
        }

        Assert.Equal(["Created", "Updated"], HistoryOf(film.Id).Select(c => c.Action.ToString()).Order());
    }

    private static async Task Save(ObbDbContext db, bool async)
    {
        if (async)
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        else
            db.SaveChanges();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Failed_save_leaves_no_records_and_the_retry_writes_them_once(bool async)
    {
        var (film, actor) = FilmAndActor();
        Save(film, actor, new Impression { Subject = film, Text = "Холод" });
        var newPage = Make.Page(FilmKinds.Film, "Чужой");
        var old = All().Count;

        var written = new List<Change>();
        await using (var db = _db.New())
        {
            Find(db, film.Id).Description = "Антарктида";
            db.Remove(db.Impressions.Single());
            db.Add(newPage);
            // Актёр не может быть режиссёром фильма в эту сторону: связь не разрешена правилами.
            var bad = db.Add(new Link(Find(db, actor.Id), Find(db, film.Id), VideoLinks.Director));

            await Assert.ThrowsAsync<DbUpdateException>(() => Save(db, async));
            Assert.Equal(old, All().Count);

            bad.State = EntityState.Detached;
            written = Written(() => Save(db, async).GetAwaiter().GetResult());
            Assert.Empty(Written(() => Save(db, async).GetAwaiter().GetResult()));
        }

        Assert.Equal(["Created Subjects", "Deleted Impressions", "Updated Subjects"],
            written.Select(c => $"{c.Action} {c.TableName}").Order());
        Assert.Equal([("Description", null, "Антарктида")],
            Fields(written.Single(c => c.Action == ChangeAction.Updated)));
        Assert.Contains(("Text", "Холод", null), Fields(written.Single(c => c.Action == ChangeAction.Deleted)));
    }

    /// <summary>Страница с правками: в истории и записи, и значения полей.</summary>
    private Subject AddEditedPage(string kind, string title)
    {
        var page = Make.Page(kind, title);
        Save(page);
        Edit(db => Find(db, page.Id).Description = "Первое описание " + title);
        return page;
    }

    private List<string> Snapshot(Guid page) =>
        HistoryOf(page)
            .Select(c => $"{c.Id} {c.Action} {c.TableName} {string.Join(",", Fields(c))}")
            .Order().ToList();

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Failed_purge_keeps_history_when_the_context_is_used_again(bool editedInThisContext)
    {
        var publisher = AddEditedPage(CoreKinds.Company, "Издатель");
        var copy = Make.Copy(Make.Work(Make.Film()));
        copy.PublisherId = publisher.Id;
        Save(copy);

        using var db = _db.New();
        var page = Bare(db, publisher.Id);
        if (editedInThisContext)
        {
            page.Description = "Второе";
            db.SaveChanges();
        }

        page.MoveToTrash();
        db.SaveChanges();
        var before = Snapshot(publisher.Id);

        db.Remove(page);
        Rejected.OnSave(db, Rejected.ForeignKey);
        Assert.Equal(before, Snapshot(publisher.Id));

        db.Entry(page).State = EntityState.Unchanged;
        var written = Assert.Single(Written(() =>
        {
            page.Description = "Третье";
            db.SaveChanges();
        }));
        Assert.Equal(ChangeAction.Updated, written.Action);
        Assert.Equal(before.Count + 1, Snapshot(publisher.Id).Count);
        Assert.Subset(Snapshot(publisher.Id).ToHashSet(), before.ToHashSet());
    }

    [Fact]
    public void Purge_succeeds_after_the_cause_of_the_failure_is_fixed()
    {
        var publisher = AddEditedPage(CoreKinds.Company, "Издатель");
        var copy = Make.Copy(Make.Work(Make.Film()));
        copy.PublisherId = publisher.Id;
        Save(copy);
        Edit(db => Find(db, publisher.Id).MoveToTrash());

        using (var db = _db.New())
        {
            db.Remove(Find(db, publisher.Id));
            Rejected.OnSave(db, Rejected.ForeignKey);

            db.Copies.Single().PublisherId = null;
            var written = Written(() => db.SaveChanges());
            Assert.Equal(["Purged Subjects", "Updated Copies"],
                written.Select(c => $"{c.Action} {c.TableName}").Order());
        }

        Assert.Equal(ChangeAction.Purged, Assert.Single(HistoryOf(publisher.Id)).Action);
    }

    [Fact]
    public void Rejected_purge_leaves_no_records_behind_in_the_context()
    {
        var film = Make.Film();
        var other = Make.Film("Чужой", "Alien");
        Save(film, other);

        using var db = _db.New();
        var page = Bare(db, film.Id);
        var notTrashed = Bare(db, other.Id);
        page.Description = "Антарктида";
        db.Remove(notTrashed);
        Assert.Throws<InvalidOperationException>(() => db.SaveChanges());

        db.Entry(notTrashed).State = EntityState.Unchanged;
        var written = Written(() => db.SaveChanges());

        Assert.Equal([("Description", null, "Антарктида")], Fields(Assert.Single(written)));
    }

    // Порядок, в котором контекст обходит страницы, не задан, поэтому пробуем оба.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Rejected_purge_of_two_pages_loses_no_history(bool trashedFirst)
    {
        var trashed = AddEditedPage(FilmKinds.Film, "В корзине");
        var live = AddEditedPage(FilmKinds.Film, "Не в корзине");
        Edit(db => Find(db, trashed.Id).MoveToTrash());
        var (ofTrashed, ofLive) = (Snapshot(trashed.Id), Snapshot(live.Id));

        using var db = _db.New();
        var ids = trashedFirst ? new[] { trashed.Id, live.Id } : [live.Id, trashed.Id];
        var pages = ids.Select(id => Bare(db, id)).ToList();
        pages.ForEach(p => db.Remove(p));
        Assert.Throws<InvalidOperationException>(() => db.SaveChanges());

        // Владелец передумал удалять, контекст тот же.
        pages.ForEach(p => db.Entry(p).State = EntityState.Unchanged);
        db.SaveChanges();

        Assert.Equal(ofTrashed, Snapshot(trashed.Id));
        Assert.Equal(ofLive, Snapshot(live.Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Purge_erases_the_history_of_the_page_and_keeps_the_rest(bool sameContext)
    {
        const string secret = "СЕКРЕТ";
        var (film, actor) = FilmAndActor();
        var other = Make.Film("Чужой", "Alien");
        Save(film, actor, other);

        using var db = _db.New();
        void Step(Action edit)
        {
            if (!sameContext)
                db.ChangeTracker.Clear();
            edit();
            db.SaveChanges();
        }

        Step(() => Find(db, film.Id).Description = secret + " описание");
        Step(() => db.Add(new CastRole(
            new Link(Find(db, film.Id), Find(db, actor.Id), VideoLinks.Actor) { Note = secret + " связь" },
            secret + " роль")));
        Step(() => db.Add(new Link(Find(db, other.Id), Find(db, film.Id), "same_mood") { Note = secret + " настроение" }));
        Step(() => db.Add(new Impression { SubjectId = film.Id, Text = secret + " впечатление" }));
        Step(() => db.Impressions.Single().Text = secret + " иначе");
        Step(() => db.Remove(db.Impressions.Single()));
        Step(() => db.Remove(db.Links.Single(l => l.Kind == "same_mood")));
        Step(() => Find(db, actor.Id).Description = "Про актёра");
        Step(() => Find(db, film.Id).MoveToTrash());
        var keptOfActor = HistoryOf(actor.Id).Where(c => c.SubjectId == actor.Id && c.OtherSubjectId != film.Id)
            .Select(c => c.Id).Order().ToList();
        var keptOfOther = HistoryOf(other.Id).Where(c => c.OtherSubjectId != film.Id && c.SubjectId == other.Id)
            .Where(c => c.OtherSubjectId is null).Select(c => c.Id).Order().ToList();
        Assert.Equal(2, keptOfActor.Count);
        Assert.Single(keptOfOther);

        Step(() => db.Remove(Find(db, film.Id)));

        var purged = Assert.Single(HistoryOf(film.Id));
        Assert.Equal((ChangeAction.Purged, film.Id, film.Id, "Subjects"),
            (purged.Action, purged.SubjectId, purged.RowId, purged.TableName));
        Assert.Equal([("Title", "Нечто / The Thing", null)], Fields(purged));
        Assert.Equal(keptOfActor, HistoryOf(actor.Id).Select(c => c.Id).Order());
        Assert.Equal(keptOfOther, HistoryOf(other.Id).Select(c => c.Id).Order());

        using var check = _db.New();
        Assert.DoesNotContain(check.ChangeFields.AsEnumerable(), f =>
            $"{f.OldValue} {f.NewValue}".Contains(secret, StringComparison.Ordinal));
        Assert.Equal(["Title"], check.ChangeFields.AsEnumerable()
            .Where(f => $"{f.OldValue} {f.NewValue}".Contains("Нечто", StringComparison.Ordinal))
            .Select(f => f.Name));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Two_linked_pages_are_purged_together(bool loaded)
    {
        var (film, actor) = FilmAndActor();
        Save(film, actor);
        Edit(db => db.Add(new CastRole(
            new Link(Find(db, film.Id), Find(db, actor.Id), VideoLinks.Actor), "Макриди")));
        Edit(db =>
        {
            Find(db, film.Id).MoveToTrash();
            Find(db, actor.Id).MoveToTrash();
        });

        Edit(db =>
        {
            if (loaded)
                db.CastRoles.IgnoreQueryFilters().Include(r => r.Link).Load();
            db.RemoveRange(Find(db, film.Id), Find(db, actor.Id));
        });

        var left = All();
        Assert.Equal(2, left.Count);
        Assert.All(left, c => Assert.Equal((ChangeAction.Purged, (Guid?)null), (c.Action, c.OtherSubjectId)));
    }

    [Fact]
    public void Module_row_is_recorded_too()
    {
        using var toy = new ToyDb();
        var page = Make.Page(Book.KindKey, "Кто идёт?");
        toy.Save(new Book { Subject = page, PageCount = 120 });
        using (var db = toy.New())
        {
            db.Books.Single().PageCount = 130;
            db.SaveChanges();
        }

        using var check = toy.New();
        var changes = check.Changes.Include(c => c.Fields).AsEnumerable().OrderBy(c => c.Action).ToList();
        Assert.Equal([ChangeAction.Created, ChangeAction.Updated], changes.Select(c => c.Action));
        Assert.Equal(page.Id, changes[1].SubjectId);
        Assert.Equal([("PageCount", "120", "130")], Fields(changes[1]));
    }
}
