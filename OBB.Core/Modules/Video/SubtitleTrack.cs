namespace OBB.Core.Modules.Video;

public enum SubtitleFormat
{
    Pgs,
    Srt,
    Ass,
    VobSub,
    Other
}

public class SubtitleTrack
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid VideoPartId { get; set; }
    public VideoPart VideoPart { get; set; } = null!;

    public int Position { get; set; }

    public string? LanguageCode { get; set; }
    public Language? Language { get; set; }

    public SubtitleFormat Format { get; set; }
    public bool IsForced { get; set; }
    public bool IsSdh { get; set; }

    /// <summary>Название дорожки, как оно записано в файле.</summary>
    public string? Title { get; set; }
}
