using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.Tests.Infrastructure;
using OBB.Tests.Toy;

namespace OBB.Tests;

public sealed class LinkRuleTests : IDisposable
{
    private readonly ToyDb _db = new();
    private readonly Subject _film = Make.Film();
    private readonly Subject _other = Make.Film("Чужой", "Alien");
    private readonly Subject _person = Make.Person();
    private readonly Subject _album = Make.Page(MusicModule.Album, "Альбом");
    private readonly Subject _atmosphere = Make.Page(CoreKinds.Atmosphere, "Холод");
    private readonly Link _director;

    public LinkRuleTests()
    {
        _director = new Link(_film, _person, VideoLinks.Director) { Position = 1 };
        _db.Save(_other, _album, _atmosphere, _director);
    }

    public void Dispose() => _db.Dispose();

    private static Subject Load(ToyDbContext db, Subject page) => db.Subjects.Single(s => s.Id == page.Id);

    private void AssertRejected(Subject from, Subject to, string kind, string constraint,
        int? position = null, int? strength = null)
    {
        using var db = _db.New();
        db.Add(new Link(Load(db, from), Load(db, to), kind) { Position = position, Strength = strength });

        Rejected.OnSave(db, constraint);
    }

    [Fact]
    public void Director_link_to_an_album_is_rejected() =>
        AssertRejected(_film, _album, VideoLinks.Director, Rejected.ForeignKey);

    [Fact]
    public void Director_link_to_an_atmosphere_is_rejected() =>
        AssertRejected(_film, _atmosphere, VideoLinks.Director, Rejected.ForeignKey);

    [Fact]
    public void Link_in_the_wrong_direction_is_rejected() =>
        AssertRejected(_person, _film, VideoLinks.Director, Rejected.ForeignKey);

    private const string Insert =
        "INSERT INTO Links (Id, FromId, FromKind, ToId, ToKind, Kind) VALUES ({0}, {1}, {2}, {3}, {4}, {5})";

    // Правило для названных видов есть, но страницы таких видов нет: отказывает ключ на Subjects.
    [Fact]
    public void Sql_cannot_lie_about_the_kind_of_the_source()
    {
        using var db = _db.New();

        Rejected.OnSql(db, Insert, Rejected.ForeignKey,
            Guid.CreateVersion7(), _film.Id, CoreKinds.Franchise, _other.Id, "film", "includes");
    }

    [Fact]
    public void Sql_cannot_lie_about_the_kind_of_the_target()
    {
        using var db = _db.New();

        Rejected.OnSql(db, Insert, Rejected.ForeignKey,
            Guid.CreateVersion7(), _film.Id, "film", _album.Id, CoreKinds.Person, VideoLinks.Director);
    }

    [Fact]
    public void Page_cannot_be_linked_to_itself() =>
        AssertRejected(_film, _film, "same_mood", Rejected.Check("CK_Links_NotSelf"));

    [Fact]
    public void Duplicate_link_is_rejected() =>
        AssertRejected(_film, _person, VideoLinks.Director,
            Rejected.Unique("Links.FromId", "Links.ToId", "Links.Kind"));

    [Fact]
    public void Duplicate_position_is_rejected()
    {
        var second = Make.Person("Другой", null);
        _db.Save(second);

        AssertRejected(_film, second, VideoLinks.Director,
            Rejected.Unique("Links.FromId", "Links.Kind", "Links.Position"), position: 1);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Strength_outside_1_to_5_is_rejected(int strength) =>
        AssertRejected(_film, _atmosphere, "atmosphere", Rejected.Check("CK_Links_Strength"), strength: strength);

    private const string InsertRole =
        "INSERT INTO CastRoles (Id, LinkId, LinkKind, CharacterName) VALUES ({0}, {1}, {2}, 'Макриди')";

    [Fact]
    public void Director_link_cannot_have_a_cast_role()
    {
        using var db = _db.New();

        Rejected.OnSql(db, InsertRole, Rejected.ForeignKey,
            Guid.CreateVersion7(), _director.Id, VideoLinks.Actor);
        Rejected.OnSql(db, InsertRole, Rejected.Check("CK_CastRoles_LinkKind"),
            Guid.CreateVersion7(), _director.Id, VideoLinks.Director);
    }

    [Fact]
    public void Same_role_twice_is_rejected()
    {
        var actor = new Link(Make.Film("Побег", null), Make.Person("Актёр", null), VideoLinks.Actor);
        _db.Save(actor, new CastRole(actor, "Макриди"));

        using var db = _db.New();
        db.Add(new CastRole(db.Links.Single(l => l.Id == actor.Id), "Макриди"));

        Rejected.OnSave(db, Rejected.Unique("CastRoles.LinkId", "CastRoles.CharacterName"));
    }

    [Fact]
    public void Book_row_cannot_be_attached_to_a_film_page()
    {
        using var db = _db.New();
        db.Add(new Book { SubjectId = _film.Id, PageCount = 1 });

        Rejected.OnSave(db, Rejected.ForeignKey);
    }

    [Fact]
    public void Book_row_cannot_take_the_kind_of_a_film_page()
    {
        using var db = _db.New();

        Rejected.OnSql(db, "INSERT INTO Books (SubjectId, Kind, PageCount) VALUES ({0}, 'film', 1)",
            Rejected.Check("CK_Books_Kind"), _film.Id);
    }

    [Fact]
    public void Person_row_cannot_be_attached_to_a_film_page()
    {
        using var db = _db.New();
        // Конструктор берёт вид у страницы, поэтому отказывает уже проверка вида.
        db.Add(new Person(Load(db, _film)));

        Rejected.OnSave(db, Rejected.Check("CK_People_Kind"));
    }

    [Fact]
    public void Sql_cannot_attach_a_person_row_to_a_film_page()
    {
        using var db = _db.New();

        Rejected.OnSql(db, "INSERT INTO People (SubjectId, Kind) VALUES ({0}, {1})", Rejected.ForeignKey,
            _film.Id, CoreKinds.Person);
    }
}
