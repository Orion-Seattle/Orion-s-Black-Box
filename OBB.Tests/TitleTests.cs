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

    private int Add(params TitleText[] titles)
    {
        using var db = _db.New();
        var item = new Item("film", new PartialDate(1995), titles);
        db.Add(item);
        db.SaveChanges();
        return item.Id;
    }

    private Item Load(int id)
    {
        using var db = _db.New();
        return db.Items.Include(i => i.Titles).Single(i => i.Id == id);
    }

    [Fact]
    public void Titles_keep_the_given_order_after_reload()
    {
        var id = Add(Russian, Original, Stylized);

        Assert.Equal("Семь / Seven / Se7en", Load(id).GetDisplayTitle());
    }

    [Fact]
    public void Titles_of_a_loaded_item_can_be_reordered()
    {
        var id = Add(Russian, Original, Stylized);

        using (var db = _db.New())
        {
            db.Items.Include(i => i.Titles).Single(i => i.Id == id).SetTitles(Stylized, Original, Russian);
            db.SaveChanges();
        }

        var item = Load(id);
        Assert.Equal("Se7en / Seven / Семь", item.GetDisplayTitle());
        Assert.Equal(3, item.Titles.Count);
        Assert.Equal("Семь", item.Titles.Single(t => t.IsRussian).Text);
        Assert.Equal("Seven", item.Titles.Single(t => t.IsOriginal).Text);
    }

    [Fact]
    public void One_title_can_be_both_russian_and_original()
    {
        var id = Add(new TitleText("Сталкер", IsRussian: true, IsOriginal: true));

        var title = Assert.Single(Load(id).Titles);
        Assert.Equal("Сталкер", title.Text);
        Assert.True(title.IsRussian);
        Assert.True(title.IsOriginal);
    }

    public static TheoryData<string, TitleText[]> InvalidTitles => new()
    {
        { "missing Russian", [Original, Stylized] },
        { "missing original", [Russian, Stylized] },
        { "two Russian", [Russian, Original, new("Семёрка", IsRussian: true)] },
        { "two originals", [Russian, Original, new("Sevn", IsOriginal: true)] },
        { "blank", [Russian, Original, new("   ")] },
        { "duplicate", [Russian, Original, new(" Seven ")] }
    };

    [Theory]
    [MemberData(nameof(InvalidTitles))]
    public void SetTitles_rejects_invalid_sets_and_keeps_the_old_one(string reason, TitleText[] titles)
    {
        var item = new Item("film", new PartialDate(1995), Russian, Original);

        var error = Assert.Throws<ArgumentException>(() => item.SetTitles(titles));

        Assert.Equal("titles", error.ParamName);
        Assert.True(item.GetDisplayTitle() == "Семь / Seven", reason);
    }

    [Theory]
    [InlineData(1, 0, "ItemTitles.ItemId")]
    [InlineData(0, 1, "ItemTitles.ItemId")]
    public void Database_rejects_a_second_russian_or_original_title(int russian, int original, string column)
    {
        var id = Add(Russian, Original);
        using var db = _db.New();

        Rejected.OnSql(db,
            "INSERT INTO ItemTitles (ItemId, Position, Text, IsRussian, IsOriginal) " +
            $"VALUES ({id}, 3, 'Другое', {russian}, {original})",
            Rejected.Unique(column));
    }

    [Theory]
    [InlineData("Семь")]
    [InlineData("Seven")]
    [InlineData("Se7en")]
    public void Item_is_found_by_any_title(string query)
    {
        var id = Add(Russian, Original, Stylized);
        Add(new TitleText("Чужой", IsRussian: true), new TitleText("Alien", IsOriginal: true));

        using var db = _db.New();

        Assert.Equal(id, Assert.Single(db.Items.Where(i => i.Titles.Any(t => t.Text == query))).Id);
    }
}
