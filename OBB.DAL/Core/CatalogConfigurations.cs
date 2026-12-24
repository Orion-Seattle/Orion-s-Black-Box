using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasPartialDate(p => p.Born, "Born");
        builder.HasPartialDate(p => p.Died, "Died");
    }
}

internal sealed class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> builder)
    {
        builder.HasKey(l => l.Code);
        builder.HasCheck(nameof(Language.Code), "\"Code\" GLOB '[a-z][a-z][a-z]'");
        builder.HasNotBlankCheck(nameof(Language.NameRu), nameof(Language.NameEn));
    }
}
