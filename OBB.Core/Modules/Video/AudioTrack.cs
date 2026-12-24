namespace OBB.Core.Modules.Video;

public enum AudioCodec
{
    TrueHd,
    DtsHdMa,
    DtsHdHra,
    Dts,
    Eac3,
    Ac3,
    Lpcm,
    Flac,
    Aac,
    Opus,
    Other
}

/// <summary>Объёмный звук поверх кодека: Atmos на TrueHD и E-AC-3, DTS:X на DTS-HD MA.</summary>
public enum ObjectAudio
{
    Atmos,
    DtsX
}

public enum TranslationKind
{
    Original,
    Dub,
    /// <summary>Многоголосый закадровый.</summary>
    Mvo,
    /// <summary>Двухголосый закадровый.</summary>
    Dvo,
    /// <summary>Авторский одноголосый.</summary>
    Avo,
    Commentary
}

public class AudioTrack
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();

    public Guid VideoPartId { get; set; }
    public VideoPart VideoPart { get; set; } = null!;

    public int Position { get; set; }

    public string? LanguageCode { get; set; }
    public Language? Language { get; set; }

    public AudioCodec Codec { get; set; }
    public ObjectAudio? ObjectAudio { get; set; }

    /// <summary>Раскладка вида 7.1, 5.1, 2.0.</summary>
    public string Channels { get; set; } = null!;

    /// <summary>Пусто, пока вид перевода неизвестен.</summary>
    public TranslationKind? Translation { get; set; }

    /// <summary>Переводчик или студия озвучивания, их страница в архиве.</summary>
    public Guid? TranslatorId { get; set; }
    public Subject? Translator { get; set; }

    public int? BitrateKbps { get; set; }

    /// <summary>Название дорожки, как оно записано в файле.</summary>
    public string? Title { get; set; }
}
