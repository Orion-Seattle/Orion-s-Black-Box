namespace OBB.Core.Modules.Video;

public enum VideoCodec
{
    Hevc,
    Avc,
    Av1,
    Vc1,
    Mpeg2,
    Other
}

public enum DolbyVisionProfile
{
    Profile5,
    Profile7Mel,
    Profile7Fel,
    Profile8,
    Unknown
}

/// <summary>
/// Видео в части копии. Строка появляется, когда файл прочитан, поэтому основные поля обязательны.
/// </summary>
public class VideoPart
{
    public Guid CopyPartId { get; set; }
    public CopyPart CopyPart { get; set; } = null!;

    public int Width { get; set; }
    public int Height { get; set; }
    public VideoCodec Codec { get; set; }

    public bool HasHdr10 { get; set; }
    public bool HasHdr10Plus { get; set; }
    public bool HasHlg { get; set; }

    /// <summary>Пусто, если Dolby Vision нет.</summary>
    public DolbyVisionProfile? DolbyVision { get; set; }

    public int? BitrateKbps { get; set; }
    public int DurationSeconds { get; set; }

    public ICollection<AudioTrack> AudioTracks { get; } = [];
    public ICollection<SubtitleTrack> SubtitleTracks { get; } = [];
}
