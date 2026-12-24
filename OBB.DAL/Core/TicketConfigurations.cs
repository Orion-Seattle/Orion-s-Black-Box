using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core;

namespace OBB.DAL.Core;

internal sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.HasOne(t => t.Item)
            .WithMany(i => i.Tickets)
            .HasForeignKey(t => t.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Вместе с ItemId: билет не может ссылаться на копию другой вещи.
        // ClientNoAction, а не Restrict: с Restrict EF сам обнулил бы CopyId у загруженного билета.
        builder.HasOne(t => t.Copy)
            .WithMany()
            .HasForeignKey(t => new { t.CopyId, t.ItemId })
            .HasPrincipalKey(c => new { c.Id, c.ItemId })
            .OnDelete(DeleteBehavior.ClientNoAction);

        builder.HasPartialDate(t => t.Watched, "Watched");
        builder.HasCheck(nameof(Ticket.Rating), "\"Rating\" BETWEEN 1 AND 10");
    }
}

internal sealed class CompanionConfiguration : IEntityTypeConfiguration<Companion>
{
    public void Configure(EntityTypeBuilder<Companion> builder)
    {
        builder.HasIndex(c => c.Name).IsUnique();
        builder.HasNotBlankCheck(nameof(Companion.Name));
    }
}

internal sealed class TicketCompanionConfiguration : IEntityTypeConfiguration<TicketCompanion>
{
    public void Configure(EntityTypeBuilder<TicketCompanion> builder)
    {
        builder.HasKey(c => new { c.TicketId, c.CompanionId });

        builder.HasOne(c => c.Ticket)
            .WithMany(t => t.Companions)
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Companion)
            .WithMany(c => c.Tickets)
            .HasForeignKey(c => c.CompanionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
