using Microsoft.EntityFrameworkCore;
using OBB.Core;
using OBB.Core.Modules.Video;

namespace OBB.DAL.Modules.Video;

/// <summary>Роли, видео и дорожки. Своих видов страниц не добавляет, поэтому и правил связей тоже.</summary>
public class VideoModule : IArchiveModule
{
    public IReadOnlyCollection<LinkKind> LinkKinds =>
    [
        new()
        {
            Key = VideoLinks.Director, NameRu = "Режиссёр", NameEn = "Director",
            ReverseNameRu = "Поставил", ReverseNameEn = "Directed"
        },
        new()
        {
            Key = VideoLinks.Actor, NameRu = "В ролях", NameEn = "Cast",
            ReverseNameRu = "Снимался в", ReverseNameEn = "Appeared in"
        },
        new()
        {
            Key = VideoLinks.Writer, NameRu = "Сценарий", NameEn = "Written by",
            ReverseNameRu = "Написал сценарий", ReverseNameEn = "Wrote"
        },
        new()
        {
            Key = VideoLinks.Composer, NameRu = "Музыка", NameEn = "Music by",
            ReverseNameRu = "Написал музыку", ReverseNameEn = "Composed for"
        },
        new()
        {
            Key = VideoLinks.Producer, NameRu = "Продюсер", NameEn = "Producer",
            ReverseNameRu = "Продюсировал", ReverseNameEn = "Produced"
        }
    ];

    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CastRoleConfiguration());
        modelBuilder.ApplyConfiguration(new VideoPartConfiguration());
        modelBuilder.ApplyConfiguration(new AudioTrackConfiguration());
        modelBuilder.ApplyConfiguration(new SubtitleTrackConfiguration());
    }
}
