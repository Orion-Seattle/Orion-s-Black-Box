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

/// <summary>Переводчик или студия озвучивания.</summary>
public class Translator
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

public class AudioTrack
{
    public int Id { get; set; }

    public int VideoPartId { get; set; }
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

    public int? TranslatorId { get; set; }
    public Translator? Translator { get; set; }

    public int? BitrateKbps { get; set; }

    /// <summary>Название дорожки, как оно записано в файле.</summary>
    public string? Title { get; set; }
}
