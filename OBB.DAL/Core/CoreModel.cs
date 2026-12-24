using Microsoft.EntityFrameworkCore;
using OBB.Core;

namespace OBB.DAL.Core;

/// <summary>Модель ядра. Конфигурации перечислены явно, чтобы не захватить чужие из модулей.</summary>
public static class CoreModel
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ItemKindConfiguration());
        modelBuilder.ApplyConfiguration(new ItemConfiguration());
        modelBuilder.ApplyConfiguration(new CollectionNumberConfiguration());
        modelBuilder.ApplyConfiguration(new ItemTitleConfiguration());
        modelBuilder.ApplyConfiguration(new ImageConfiguration());

        modelBuilder.ApplyConfiguration(new PersonConfiguration());
        modelBuilder.ApplyConfiguration(new CreditRoleConfiguration());
        modelBuilder.ApplyConfiguration(new CreditConfiguration());
        modelBuilder.ApplyConfiguration(new GenreConfiguration());
        modelBuilder.ApplyConfiguration(new ItemGenreConfiguration());
        modelBuilder.ApplyConfiguration(new FranchiseConfiguration());
        modelBuilder.ApplyConfiguration(new FranchiseItemConfiguration());
        modelBuilder.ApplyConfiguration(new AtmosphereConfiguration());
        modelBuilder.ApplyConfiguration(new ItemAtmosphereConfiguration());
        modelBuilder.ApplyConfiguration(new LinkKindConfiguration());
        modelBuilder.ApplyConfiguration(new ItemLinkConfiguration());
        modelBuilder.ApplyConfiguration(new LanguageConfiguration());

        modelBuilder.ApplyConfiguration(new PublisherConfiguration());
        modelBuilder.ApplyConfiguration(new CopyConfiguration());
        modelBuilder.ApplyConfiguration(new CopyPartConfiguration());
        modelBuilder.ApplyConfiguration(new DiskConfiguration());
        modelBuilder.ApplyConfiguration(new StoredFileConfiguration());
        modelBuilder.ApplyConfiguration(new FileCheckConfiguration());

        modelBuilder.ApplyConfiguration(new TicketConfiguration());
        modelBuilder.ApplyConfiguration(new CompanionConfiguration());
        modelBuilder.ApplyConfiguration(new TicketCompanionConfiguration());

        modelBuilder.Entity<Genre>().HasData(CoreSeed.Genres);
        modelBuilder.Entity<Language>().HasData(CoreSeed.Languages);
    }
}
