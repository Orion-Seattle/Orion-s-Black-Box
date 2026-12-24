using Microsoft.EntityFrameworkCore;

namespace OBB.DAL.Modules.Video;

/// <summary>Видео и дорожки в частях копии. Своих видов вещей не добавляет.</summary>
public class VideoModule : IArchiveModule
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new VideoPartConfiguration());
        modelBuilder.ApplyConfiguration(new TranslatorConfiguration());
        modelBuilder.ApplyConfiguration(new AudioTrackConfiguration());
        modelBuilder.ApplyConfiguration(new SubtitleTrackConfiguration());
    }
}
