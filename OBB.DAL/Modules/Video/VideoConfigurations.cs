using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OBB.Core.Modules.Video;

namespace OBB.DAL.Modules.Video;

internal sealed class CastRoleConfiguration : IEntityTypeConfiguration<CastRole>
{
    public void Configure(EntityTypeBuilder<CastRole> builder)
    {
        // Вместе с LinkKind: роль бывает только у актёрской связи.
        builder.HasOne(r => r.Link)
            .WithMany()
            .HasForeignKey(r => new { r.LinkId, r.LinkKind })
            .HasPrincipalKey(l => new { l.Id, l.Kind })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasTrashFilter(r => r.Link.From.DeletedAt == null && r.Link.To.DeletedAt == null);
        builder.HasHistory(nameof(CastRole.LinkId));

        builder.HasIndex(r => new { r.LinkId, r.CharacterName }).IsUnique();

        builder.HasCheck(nameof(CastRole.LinkKind), $"\"LinkKind\" = '{VideoLinks.Actor}'");
        builder.HasNotBlankCheck(nameof(CastRole.CharacterName));
    }
}

internal sealed class VideoPartConfiguration : IEntityTypeConfiguration<VideoPart>
{
    public void Configure(EntityTypeBuilder<VideoPart> builder)
    {
        builder.HasKey(v => v.CopyPartId);

        builder.HasOne(v => v.CopyPart)
            .WithOne()
            .HasForeignKey<VideoPart>(v => v.CopyPartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasPositiveCheck(
            nameof(VideoPart.Width), nameof(VideoPart.Height),
            nameof(VideoPart.DurationSeconds), nameof(VideoPart.BitrateKbps));
        builder.HasCheck("Hdr10Plus", "\"HasHdr10Plus\" = 0 OR \"HasHdr10\" = 1");
    }
}

internal sealed class AudioTrackConfiguration : IEntityTypeConfiguration<AudioTrack>
{
    public void Configure(EntityTypeBuilder<AudioTrack> builder)
    {
        builder.HasOne(t => t.VideoPart)
            .WithMany(v => v.AudioTracks)
            .HasForeignKey(t => t.VideoPartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Language)
            .WithMany()
            .HasForeignKey(t => t.LanguageCode)
            .OnDelete(DeleteBehavior.ClientNoAction);

        builder.HasOne(t => t.Translator)
            .WithMany()
            .HasForeignKey(t => t.TranslatorId)
            .OnDelete(DeleteBehavior.ClientNoAction);

        builder.HasIndex(t => new { t.VideoPartId, t.Position }).IsUnique();

        builder.HasPositiveCheck(nameof(AudioTrack.Position), nameof(AudioTrack.BitrateKbps));
        builder.HasCheck(nameof(AudioTrack.Channels),
            "\"Channels\" GLOB '[0-9].[0-9]' OR \"Channels\" GLOB '[0-9][0-9].[0-9]'");
        builder.HasCheck("ObjectAudioCodec",
            "\"ObjectAudio\" IS NULL " +
            "OR (\"ObjectAudio\" = 'Atmos' AND \"Codec\" IN ('TrueHd','Eac3')) " +
            "OR (\"ObjectAudio\" = 'DtsX' AND \"Codec\" = 'DtsHdMa')");
        // IS NOT, чтобы неизвестный вид перевода (NULL) не решал за правило.
        builder.HasCheck("OriginalHasNoTranslator", "\"Translation\" IS NOT 'Original' OR \"TranslatorId\" IS NULL");
    }
}

internal sealed class SubtitleTrackConfiguration : IEntityTypeConfiguration<SubtitleTrack>
{
    public void Configure(EntityTypeBuilder<SubtitleTrack> builder)
    {
        builder.HasOne(t => t.VideoPart)
            .WithMany(v => v.SubtitleTracks)
            .HasForeignKey(t => t.VideoPartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Language)
            .WithMany()
            .HasForeignKey(t => t.LanguageCode)
            .OnDelete(DeleteBehavior.ClientNoAction);

        builder.HasIndex(t => new { t.VideoPartId, t.Position }).IsUnique();
        builder.HasPositiveCheck(nameof(SubtitleTrack.Position));
    }
}
