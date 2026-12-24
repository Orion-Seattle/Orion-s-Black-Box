using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.DAL;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class ConstraintTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private static Item Released(PartialDate date) =>
        new("film", date, new TitleText("Вещь", IsRussian: true, IsOriginal: true));

    [Theory]
    [InlineData(1982, 2, 31, "CK_Items_ReleaseDay")]
    [InlineData(2023, 2, 29, "CK_Items_ReleaseDay")]
    [InlineData(1982, null, 5, "CK_Items_ReleaseDay")]
    // До нашей эры календарь не проверяется, и отказать может только правило «день без месяца».
    [InlineData(-500, null, 5, "CK_Items_ReleaseDayHasMonth")]
    [InlineData(1982, 13, null, "CK_Items_ReleaseMonth")]
    public void Impossible_date_is_rejected(int year, int? month, int? day, string constraint)
    {
        using var db = _db.New();
        db.Add(Released(new PartialDate(year, month, day)));

        Rejected.OnSave(db, Rejected.Check(constraint));
    }

    [Theory]
    [InlineData(1982, null, null)]
    [InlineData(1982, 6, null)]
    [InlineData(2024, 2, 29)]
    public void Partial_and_leap_dates_are_accepted(int year, int? month, int? day)
    {
        var date = new PartialDate(year, month, day);
        using (var db = _db.New())
        {
            db.Add(Released(date));
            db.SaveChanges();
        }

        using var check = _db.New();

        Assert.Equal(date, Assert.Single(check.Items).Released);
    }

    private void AssertRejected(Action<ObbDbContext, Item> arrange, string constraint)
    {
        using var db = _db.New();
        var film = Make.Film();
        db.Add(film);
        db.SaveChanges();

        arrange(db, film.Item);

        Rejected.OnSave(db, constraint);
    }

    [Theory]
    [InlineData(@"F:\x")]
    [InlineData(@"\x")]
    [InlineData("/x")]
    public void Absolute_file_path_is_rejected(string path) =>
        AssertRejected(
            (db, item) => db.Add(Make.StoredFile(Make.Part(Make.Copy(item)), Make.Disk(), path)),
            Rejected.Check("CK_Files_RelativePath_Relative"));

    private static VideoPart Video(Item item) =>
        new() { CopyPart = Make.Part(Make.Copy(item)), Width = 3840, Height = 2160, DurationSeconds = 6500 };

    private static AudioTrack Audio(Item item, AudioCodec codec, ObjectAudio objectAudio) =>
        new() { VideoPart = Video(item), Position = 1, Codec = codec, ObjectAudio = objectAudio, Channels = "7.1" };

    [Theory]
    [InlineData(AudioCodec.DtsHdMa, ObjectAudio.Atmos)]
    [InlineData(AudioCodec.TrueHd, ObjectAudio.DtsX)]
    public void Object_audio_on_a_wrong_codec_is_rejected(AudioCodec codec, ObjectAudio objectAudio) =>
        AssertRejected(
            (db, item) => db.Add(Audio(item, codec, objectAudio)),
            Rejected.Check("CK_AudioTracks_ObjectAudioCodec"));

    [Theory]
    [InlineData(AudioCodec.TrueHd, ObjectAudio.Atmos)]
    [InlineData(AudioCodec.DtsHdMa, ObjectAudio.DtsX)]
    public void Object_audio_on_a_suitable_codec_is_accepted(AudioCodec codec, ObjectAudio objectAudio)
    {
        using (var db = _db.New())
        {
            var film = Make.Film();
            db.AddRange(film, Audio(film.Item, codec, objectAudio));
            db.SaveChanges();
        }

        using var check = _db.New();
        var track = Assert.Single(check.AudioTracks);
        Assert.Equal((codec, objectAudio), (track.Codec, track.ObjectAudio));
    }

    [Fact]
    public void Hdr10_plus_without_hdr10_is_rejected() =>
        AssertRejected(
            (db, item) =>
            {
                var video = Video(item);
                video.HasHdr10Plus = true;
                db.Add(video);
            },
            Rejected.Check("CK_VideoParts_Hdr10Plus"));

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Rating_outside_1_to_10_is_rejected(int rating) =>
        AssertRejected(
            (db, item) =>
            {
                var ticket = Make.Ticket(item);
                ticket.Rating = rating;
                db.Add(ticket);
            },
            Rejected.Check("CK_Tickets_Rating"));

    [Fact]
    public void Atmosphere_strength_above_5_is_rejected() =>
        AssertRejected(
            (db, item) => db.Add(new ItemAtmosphere
            {
                Item = item, Atmosphere = new Atmosphere { NameRu = "Холод", NameEn = "Cold" }, Strength = 6
            }),
            Rejected.Check("CK_ItemAtmospheres_Strength"));

    [Fact]
    public void Second_main_image_is_rejected() =>
        AssertRejected(
            (db, item) => db.AddRange(
                new Image { Item = item, RelativePath = "a.jpg", IsMain = true },
                new Image { Item = item, RelativePath = "b.jpg", IsMain = true }),
            Rejected.Unique("Images.ItemId"));

    [Theory]
    [InlineData("abc")]
    [InlineData("E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855")]
    [InlineData("g3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855")]
    public void Bad_sha256_is_rejected(string sha256) =>
        AssertRejected(
            (db, item) =>
            {
                var part = Make.Part(Make.Copy(item));
                part.Sha256 = sha256;
                db.Add(part);
            },
            Rejected.Check("CK_CopyParts_Sha256_Hex"));

    [Fact]
    public void Unknown_enum_word_is_rejected()
    {
        using var db = _db.New();
        var film = Make.Film();
        db.AddRange(film, Make.Copy(film.Item, CopyClass.Standard));
        db.SaveChanges();

        Rejected.OnSql(db, "UPDATE Copies SET Class = 'Platinum'", Rejected.Check("CK_Copies_Class"));
    }
}
