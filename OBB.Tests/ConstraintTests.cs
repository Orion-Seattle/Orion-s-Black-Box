using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.DAL;
using OBB.Tests.Infrastructure;

namespace OBB.Tests;

public sealed class ConstraintTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private static Work Released(PartialDate date) => new(Make.Film(), date);

    [Theory]
    [InlineData(1982, 2, 31, "CK_Works_ReleaseDay")]
    [InlineData(2023, 2, 29, "CK_Works_ReleaseDay")]
    [InlineData(1982, null, 5, "CK_Works_ReleaseDay")]
    // До нашей эры календарь не проверяется, и отказать может только правило «день без месяца».
    [InlineData(-500, null, 5, "CK_Works_ReleaseDayHasMonth")]
    [InlineData(1982, 13, null, "CK_Works_ReleaseMonth")]
    // Нулевого года не бывает.
    [InlineData(0, null, null, "CK_Works_ReleaseYear")]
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

        Assert.Equal(date, Assert.Single(check.Works).Released);
    }

    [Fact]
    public void Year_zero_in_an_optional_date_is_rejected()
    {
        using var db = _db.New();
        db.Add(new Person(Make.Person()) { Born = new PartialDate(0) });

        Rejected.OnSave(db, Rejected.Check("CK_People_BornYear"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("то же")]
    public void Change_field_with_equal_values_is_rejected(string? value)
    {
        using var db = _db.New();
        var change = new Change
        {
            SubjectId = Guid.CreateVersion7(), RowId = Guid.CreateVersion7(), TableName = "Subjects",
            Action = ChangeAction.Updated, ChangedAt = DateTime.UtcNow
        };
        change.Fields.Add(new ChangeField { Name = "Description", OldValue = value, NewValue = value });
        db.Add(change);

        Rejected.OnSave(db, Rejected.Check("CK_ChangeFields_Differs"));
    }

    public static TheoryData<PartialDate?> OptionalDates => new(null, new PartialDate(1951), new PartialDate(1951, 3, 17));

    [Theory]
    [MemberData(nameof(OptionalDates))]
    public void Optional_date_is_empty_partial_or_full(PartialDate? date)
    {
        using (var db = _db.New())
        {
            var group = Make.Page(CoreKinds.Group, "Группа");
            var person = Make.Person();
            db.AddRange(new Person(person) { Born = date },
                new Link(group, person, "member") { Started = date });
            db.SaveChanges();
        }

        using var check = _db.New();

        Assert.Equal(date, Assert.Single(check.People).Born);
        Assert.Null(Assert.Single(check.People).Died);
        Assert.Equal(date, Assert.Single(check.Links).Started);
    }

    [Theory]
    [InlineData("BornYear = 0", "CK_People_BornYear")]
    [InlineData("BornYear = NULL, BornMonth = 5", "CK_People_BornMonthHasYear")]
    [InlineData("BornYear = -500, BornDay = 5", "CK_People_BornDayHasMonth")]
    [InlineData("BornYear = 1982, BornMonth = 2, BornDay = 31", "CK_People_BornDay")]
    public void Sql_cannot_write_an_impossible_optional_date(string assignment, string constraint)
    {
        using var db = _db.New();
        db.Add(new Person(Make.Person()));
        db.SaveChanges();

        Rejected.OnSql(db, $"UPDATE People SET {assignment}", Rejected.Check(constraint));
    }

    private void AssertRejected(Action<ObbDbContext, Work> arrange, string constraint)
    {
        using var db = _db.New();
        var work = Make.Work(Make.Film());
        db.Add(work);
        db.SaveChanges();

        arrange(db, work);

        Rejected.OnSave(db, constraint);
    }

    [Theory]
    [InlineData(@"F:\x")]
    [InlineData(@"\x")]
    [InlineData("/x")]
    public void Absolute_file_path_is_rejected(string path) =>
        AssertRejected(
            (db, work) => db.Add(Make.StoredFile(Make.Part(Make.Copy(work)), Make.Disk(), path)),
            Rejected.Check("CK_Files_RelativePath_Relative"));

    [Theory]
    [InlineData(@"C:\a.jpg")]
    [InlineData("/a.jpg")]
    public void Absolute_image_path_is_rejected(string path) =>
        AssertRejected(
            (db, work) => db.Add(new Image { Subject = work.Subject, RelativePath = path }),
            Rejected.Check("CK_Images_RelativePath_Relative"));

    private static CopyPart Folder(Work work, string entryPath)
    {
        var part = Make.Part(Make.Copy(work));
        part.Layout = PartLayout.Folder;
        part.EntryPath = entryPath;
        return part;
    }

    [Theory]
    [InlineData(@"C:\game.exe", "CK_CopyParts_EntryPath_Relative")]
    [InlineData(@"\BDMV\index.bdmv", "CK_CopyParts_EntryPath_Relative")]
    [InlineData("  ", "CK_CopyParts_EntryPath_NotBlank")]
    public void Bad_entry_path_is_rejected(string path, string constraint) =>
        AssertRejected((db, work) => db.Add(Folder(work, path)), Rejected.Check(constraint));

    [Fact]
    public void Entry_path_on_a_file_part_is_rejected() =>
        AssertRejected(
            (db, work) =>
            {
                var part = Make.Part(Make.Copy(work));
                part.EntryPath = "index.bdmv";
                db.Add(part);
            },
            Rejected.Check("CK_CopyParts_EntryPathInFolder"));

    private static VideoPart Video(Work work) =>
        new() { CopyPart = Make.Part(Make.Copy(work)), Width = 3840, Height = 2160, DurationSeconds = 6500 };

    private static AudioTrack Audio(Work work, AudioCodec codec, ObjectAudio objectAudio) =>
        new() { VideoPart = Video(work), Position = 1, Codec = codec, ObjectAudio = objectAudio, Channels = "7.1" };

    [Theory]
    [InlineData(AudioCodec.DtsHdMa, ObjectAudio.Atmos)]
    [InlineData(AudioCodec.TrueHd, ObjectAudio.DtsX)]
    public void Object_audio_on_a_wrong_codec_is_rejected(AudioCodec codec, ObjectAudio objectAudio) =>
        AssertRejected(
            (db, work) => db.Add(Audio(work, codec, objectAudio)),
            Rejected.Check("CK_AudioTracks_ObjectAudioCodec"));

    [Theory]
    [InlineData(AudioCodec.TrueHd, ObjectAudio.Atmos)]
    [InlineData(AudioCodec.Eac3, ObjectAudio.Atmos)]
    [InlineData(AudioCodec.DtsHdMa, ObjectAudio.DtsX)]
    public void Object_audio_on_a_suitable_codec_is_accepted(AudioCodec codec, ObjectAudio objectAudio)
    {
        using (var db = _db.New())
        {
            db.Add(Audio(Make.Work(Make.Film()), codec, objectAudio));
            db.SaveChanges();
        }

        using var check = _db.New();
        var track = Assert.Single(check.AudioTracks);
        Assert.Equal((codec, objectAudio), (track.Codec, track.ObjectAudio!.Value));
    }

    [Fact]
    public void Hdr10_plus_without_hdr10_is_rejected() =>
        AssertRejected(
            (db, work) =>
            {
                var video = Video(work);
                video.HasHdr10Plus = true;
                db.Add(video);
            },
            Rejected.Check("CK_VideoParts_Hdr10Plus"));

    [Fact]
    public void Second_main_image_is_rejected() =>
        AssertRejected(
            (db, work) => db.AddRange(
                new Image { Subject = work.Subject, RelativePath = "a.jpg", IsMain = true },
                new Image { Subject = work.Subject, RelativePath = "b.jpg", IsMain = true }),
            Rejected.Unique("Images.SubjectId"));

    public static TheoryData<string> BadSha => new(
        "abc",
        "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855",
        "g3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855");

    [Theory]
    [MemberData(nameof(BadSha))]
    public void Bad_sha256_is_rejected(string sha256) =>
        AssertRejected(
            (db, work) =>
            {
                var part = Make.Part(Make.Copy(work));
                part.Sha256 = sha256;
                db.Add(part);
            },
            Rejected.Check("CK_CopyParts_Sha256_Hex"));

    private static FileCheck Check(Work work, FileCheckResult result, string? actual) => new()
    {
        File = Make.StoredFile(Make.Part(Make.Copy(work)), Make.Disk()),
        CheckedAt = DateTime.UtcNow,
        Result = result,
        ActualSha256 = actual
    };

    [Fact]
    public void Mismatch_without_a_hash_is_rejected() =>
        AssertRejected(
            (db, work) => db.Add(Check(work, FileCheckResult.Mismatch, null)),
            Rejected.Check("CK_FileChecks_MismatchHasSha256"));

    [Fact]
    public void Mismatch_with_a_bad_hash_is_rejected() =>
        AssertRejected(
            (db, work) => db.Add(Check(work, FileCheckResult.Mismatch, "abc")),
            Rejected.Check("CK_FileChecks_ActualSha256_Hex"));

    [Theory]
    [InlineData("Copies", "Class", "Platinum")]
    [InlineData("CopyParts", "Layout", "Zip")]
    [InlineData("FileChecks", "Result", "Fine")]
    public void Unknown_enum_word_is_rejected(string table, string column, string word)
    {
        using var db = _db.New();
        db.Add(Check(Make.Work(Make.Film()), FileCheckResult.Ok, null));
        db.SaveChanges();

        Rejected.OnSql(db, $"UPDATE {table} SET {column} = '{word}'", Rejected.Check($"CK_{table}_{column}"));
    }
}
