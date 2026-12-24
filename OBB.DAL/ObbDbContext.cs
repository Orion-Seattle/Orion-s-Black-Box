using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Films;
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

    public DbSet<ItemKind> ItemKinds => Set<ItemKind>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<CollectionNumber> CollectionNumbers => Set<CollectionNumber>();
    public DbSet<ItemTitle> ItemTitles => Set<ItemTitle>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<CreditRole> CreditRoles => Set<CreditRole>();
    public DbSet<Credit> Credits => Set<Credit>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<ItemGenre> ItemGenres => Set<ItemGenre>();
    public DbSet<Franchise> Franchises => Set<Franchise>();
    public DbSet<FranchiseItem> FranchiseItems => Set<FranchiseItem>();
    public DbSet<Image> Images => Set<Image>();
    public DbSet<Atmosphere> Atmospheres => Set<Atmosphere>();
    public DbSet<ItemAtmosphere> ItemAtmospheres => Set<ItemAtmosphere>();
    public DbSet<LinkKind> LinkKinds => Set<LinkKind>();
    public DbSet<ItemLink> ItemLinks => Set<ItemLink>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Copy> Copies => Set<Copy>();
    public DbSet<CopyPart> CopyParts => Set<CopyPart>();
    public DbSet<Disk> Disks => Set<Disk>();
    public DbSet<StoredFile> Files => Set<StoredFile>();
    public DbSet<FileCheck> FileChecks => Set<FileCheck>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Companion> Companions => Set<Companion>();
    public DbSet<TicketCompanion> TicketCompanions => Set<TicketCompanion>();

    public DbSet<VideoPart> VideoParts => Set<VideoPart>();
    public DbSet<Translator> Translators => Set<Translator>();
    public DbSet<AudioTrack> AudioTracks => Set<AudioTrack>();
    public DbSet<SubtitleTrack> SubtitleTracks => Set<SubtitleTrack>();

    public DbSet<Film> Films => Set<Film>();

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

        // Два модуля могут назвать одну и ту же роль, например композитора.
        modelBuilder.Entity<ItemKind>().HasData(Modules.SelectMany(m => m.ItemKinds).DistinctBy(k => k.Key));
        modelBuilder.Entity<CreditRole>().HasData(Modules.SelectMany(m => m.CreditRoles).DistinctBy(r => r.Key));
        modelBuilder.Entity<LinkKind>().HasData(
            CoreSeed.LinkKinds.Concat(Modules.SelectMany(m => m.LinkKinds)).DistinctBy(k => k.Key));

        modelBuilder.AddEnumChecks();
    }
}
