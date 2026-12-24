using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Modules.Films;

namespace OBB.DAL.Modules.Films;

internal sealed class FilmConfiguration : IEntityTypeConfiguration<Film>
{
    public void Configure(EntityTypeBuilder<Film> builder)
    {
        builder.HasIndex(f => f.ImdbId).IsUnique();
        builder.HasCheck(nameof(Film.ImdbId),
            "\"ImdbId\" GLOB 'tt[0-9]*' AND substr(\"ImdbId\", 3) NOT GLOB '*[^0-9]*'");
    }
}
