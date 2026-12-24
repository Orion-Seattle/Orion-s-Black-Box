using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class TitleTests : IDisposable
{
    private static readonly TitleText Russian = new("Семь", IsRussian: true);
    private static readonly TitleText Original = new("Seven", IsOriginal: true);
    private static readonly TitleText Stylized = new("Se7en");

    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private Guid Add(params TitleText[] titles)
    {
        using var db = _db.New();
        var page = new Subject("film", titles);
        db.Add(page);
        db.SaveChanges();
        return page.Id;
    }

    private Subject Load(Guid id)
    {
        using var db = _db.New();
        return db.Subjects.Include(s => s.Titles).Single(s => s.Id == id);
    }

    [Fact]
    public void Titles_keep_the_given_order_after_reload()
    {
        var id = Add(Russian, Original, Stylized);

        Assert.Equal("Семь / Seven / Se7en", Load(id).GetDisplayTitle());
    }

    [Fact]
    public void Titles_of_a_loaded_page_can_be_reordered()
    {
        var id = Add(Russian, Original, Stylized);

        using (var db = _db.New())
        {
            db.Subjects.Include(s => s.Titles).Single(s => s.Id == id).SetTitles(Stylized, Original, Russian);
            db.SaveChanges();
        }

        var page = Load(id);
        Assert.Equal("Se7en / Seven / Семь", page.GetDisplayTitle());
        Assert.Equal(3, page.Titles.Count);
        Assert.Equal("Семь", page.Titles.Single(t => t.IsRussian).Text);
        Assert.Equal("Seven", page.Titles.Single(t => t.IsOriginal).Text);
    }

    [Fact]
    public void One_title_can_be_both_russian_and_original()
    {
        var id = Add(new TitleText("Сталкер", IsRussian: true, IsOriginal: true));

        var title = Assert.Single(Load(id).Titles);
        Assert.True(title.IsRussian);
        Assert.True(title.IsOriginal);
    }

    [Fact]
    public void Single_title_without_flags_is_enough()
    {
        var id = Add(Stylized);

        var title = Assert.Single(Load(id).Titles);
        Assert.Equal(("Se7en", false, false), (title.Text, title.IsRussian, title.IsOriginal));
    }

    public static TheoryData<string, TitleText[]> InvalidTitles => new()
    {
        { "none", [] },
        { "two Russian", [Russian, Original, new("Семёрка", IsRussian: true)] },
        { "two originals", [Russian, Original, new("Sevn", IsOriginal: true)] },
        { "blank", [Russian, Original, new("   ")] },
        { "duplicate", [Russian, Original, new(" Seven ")] }
    };

    [Theory]
    [MemberData(nameof(InvalidTitles))]
    public void SetTitles_rejects_invalid_sets_and_keeps_the_old_one(string reason, TitleText[] titles)
    {
        var page = new Subject("film", Russian, Original);

        var error = Assert.Throws<ArgumentException>(() => page.SetTitles(titles));

        Assert.Equal("titles", error.ParamName);
        Assert.True(page.GetDisplayTitle() == "Семь / Seven", reason);
    }

    private void AssertSqlRejected(string text, int position, bool russian, bool original, string constraint)
    {
        var id = Add(Russian, Original);
        using var db = _db.New();

        Rejected.OnSql(db,
            "INSERT INTO Titles (Id, SubjectId, Position, Text, IsRussian, IsOriginal) " +
            "VALUES ({0}, {1}, {2}, {3}, {4}, {5})",
            constraint, Guid.CreateVersion7(), id, position, text, russian, original);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Database_rejects_a_second_russian_or_original_title(bool russian, bool original) =>
        AssertSqlRejected("Другое", 3, russian, original, Rejected.Unique("Titles.SubjectId"));

    [Fact]
    public void Database_rejects_a_repeated_title() =>
        AssertSqlRejected("Seven", 3, false, false, Rejected.Unique("Titles.SubjectId", "Titles.Text"));

    [Fact]
    public void Database_rejects_a_taken_position() =>
        AssertSqlRejected("Другое", 1, false, false, Rejected.Unique("Titles.SubjectId", "Titles.Position"));

    [Fact]
    public void Database_rejects_a_blank_title() =>
        AssertSqlRejected("  ", 3, false, false, Rejected.Check("CK_Titles_Text_NotBlank"));

    [Theory]
    [InlineData("Семь")]
    [InlineData("Seven")]
    [InlineData("Se7en")]
    public void Page_is_found_by_any_title(string query)
    {
        var id = Add(Russian, Original, Stylized);
        Add(new TitleText("Чужой", IsRussian: true), new TitleText("Alien", IsOriginal: true));

        using var db = _db.New();

        Assert.Equal(id, Assert.Single(db.Subjects.Where(s => s.Titles.Any(t => t.Text == query))).Id);
    }
}
