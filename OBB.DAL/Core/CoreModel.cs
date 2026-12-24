using Microsoft.EntityFrameworkCore;
using OBB.Core;

namespace OBB.DAL.Core;

/// <summary>Модель ядра. Конфигурации перечислены явно, чтобы не захватить чужие из модулей.</summary>
public static class CoreModel
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SubjectKindConfiguration());
        modelBuilder.ApplyConfiguration(new SubjectConfiguration());
        modelBuilder.ApplyConfiguration(new TitleConfiguration());
        modelBuilder.ApplyConfiguration(new ImageConfiguration());

        modelBuilder.ApplyConfiguration(new LinkKindConfiguration());
        modelBuilder.ApplyConfiguration(new LinkRuleConfiguration());
        modelBuilder.ApplyConfiguration(new LinkConfiguration());

        modelBuilder.ApplyConfiguration(new PersonConfiguration());
        modelBuilder.HasSubjectOfKind<Person>(CoreKinds.Person, p => p.Subject);
        modelBuilder.ApplyConfiguration(new LanguageConfiguration());

        modelBuilder.ApplyConfiguration(new WorkConfiguration());
        modelBuilder.ApplyConfiguration(new CopyConfiguration());
        modelBuilder.ApplyConfiguration(new CopyPartConfiguration());
        modelBuilder.ApplyConfiguration(new PartContentConfiguration());
        modelBuilder.ApplyConfiguration(new DiskConfiguration());
        modelBuilder.ApplyConfiguration(new StoredFileConfiguration());
        modelBuilder.ApplyConfiguration(new FileCheckConfiguration());

        modelBuilder.ApplyConfiguration(new ImpressionConfiguration());
        modelBuilder.ApplyConfiguration(new ChangeConfiguration());
        modelBuilder.ApplyConfiguration(new ChangeFieldConfiguration());

        modelBuilder.Entity<Language>().HasData(CoreSeed.Languages);
    }
}
