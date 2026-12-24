using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Video;
using OBB.DAL.Core;
using OBB.DAL.Modules.Films;
using OBB.DAL.Modules.Video;

namespace OBB.DAL;

public class ObbDbContext : DbContext
{
    public ObbDbContext(DbContextOptions<ObbDbContext> options) : base(options)
    {
    }

    /// <summary>Для наследников с другим набором модулей: у каждого типа контекста своя модель.</summary>
    protected ObbDbContext(DbContextOptions options) : base(options)
    {
    }

    /// <summary>Подключённые модули. Новый модуль добавляется сюда.</summary>
    protected virtual IReadOnlyList<IArchiveModule> Modules { get; } = [new VideoModule(), new FilmsModule()];

    public DbSet<SubjectKind> SubjectKinds => Set<SubjectKind>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Title> Titles => Set<Title>();
    public DbSet<Image> Images => Set<Image>();
    public DbSet<LinkKind> LinkKinds => Set<LinkKind>();
    public DbSet<LinkRule> LinkRules => Set<LinkRule>();
    public DbSet<Link> Links => Set<Link>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Work> Works => Set<Work>();
    public DbSet<Copy> Copies => Set<Copy>();
    public DbSet<CopyPart> CopyParts => Set<CopyPart>();
    public DbSet<PartContent> PartContents => Set<PartContent>();
    public DbSet<Disk> Disks => Set<Disk>();
    public DbSet<StoredFile> Files => Set<StoredFile>();
    public DbSet<FileCheck> FileChecks => Set<FileCheck>();
    public DbSet<Impression> Impressions => Set<Impression>();

    public DbSet<CastRole> CastRoles => Set<CastRole>();
    public DbSet<VideoPart> VideoParts => Set<VideoPart>();
    public DbSet<AudioTrack> AudioTracks => Set<AudioTrack>();
    public DbSet<SubtitleTrack> SubtitleTracks => Set<SubtitleTrack>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Enum хранится словом, чтобы база читалась без программы.
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        CoreModel.Configure(modelBuilder);

        foreach (var module in Modules)
            module.Configure(modelBuilder);

        SeedCatalogs(modelBuilder);

        modelBuilder.UseAssignedGuidKeys();
        modelBuilder.AddEnumChecks();
    }

    private void SeedCatalogs(ModelBuilder modelBuilder)
    {
        var subjectKinds = Merge(
            CoreSeed.SubjectKinds.Concat(Modules.SelectMany(m => m.SubjectKinds)),
            k => k.Key, k => (k.NameRu, k.NameEn, k.IsWork));

        modelBuilder.Entity<SubjectKind>().HasData(subjectKinds);
        modelBuilder.Entity<LinkKind>().HasData(Merge(
            CoreSeed.LinkKinds.Concat(Modules.SelectMany(m => m.LinkKinds)),
            k => k.Key, k => (k.NameRu, k.NameEn, k.ReverseNameRu, k.ReverseNameEn)));
        modelBuilder.Entity<LinkRule>().HasData(
            CoreSeed.LinkRules
                .Concat(CoreSeed.CommonLinkRules(subjectKinds))
                .Concat(Modules.SelectMany(m => m.LinkRules))
                .DistinctBy(r => (r.LinkKind, r.FromKind, r.ToKind)));
    }

    /// <summary>
    /// Два модуля могут принести одну и ту же строку, но не разный смысл под одним ключом.
    /// </summary>
    private static List<T> Merge<T, TContent>(IEnumerable<T> rows, Func<T, string> key, Func<T, TContent> content) =>
        rows.GroupBy(key)
            .Select(same => same.Select(content).Distinct().Count() == 1
                ? same.First()
                : throw new InvalidOperationException($"Модули по-разному описывают «{same.Key}»."))
            .ToList();
}
