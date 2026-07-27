using Microsoft.EntityFrameworkCore;
using OBB.Core.Models;
using OBB.Core.Models.Audio;
using OBB.Core.Models.Video;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ObbDbContext context)
    {
        if (await context.Languages.AnyAsync())
        {
            return;
        }

        await context.Languages.AddRangeAsync(
            new Language { Title = "English", Code = "eng" },
            new Language { Title = "Ukrainian", Code = "ukr" },
            new Language { Title = "Russian", Code = "rus" },
            new Language { Title = "Japanese", Code = "jpn" },
            new Language { Title = "French", Code = "fra" },
            new Language { Title = "German", Code = "deu" },
            new Language { Title = "Spanish", Code = "spa" },
            new Language { Title = "Italian", Code = "ita" },
            new Language { Title = "Korean", Code = "kor" },
            new Language { Title = "Chinese", Code = "zho" }
        );

        await context.VideoResolutions.AddRangeAsync(
            new VideoResolution { Title = "8K UHD (4320p)" },
            new VideoResolution { Title = "4K UHD (2160p)" },
            new VideoResolution { Title = "Full HD (1080p)" },
            new VideoResolution { Title = "HD (720p)" },
            new VideoResolution { Title = "SD (480p/576p)" }
        );

        await context.VideoCodecs.AddRangeAsync(
            new VideoCodec { Title = "HEVC (H.265)" },
            new VideoCodec { Title = "AVC (H.264)" },
            new VideoCodec { Title = "AV1" },
            new VideoCodec { Title = "VC-1" },
            new VideoCodec { Title = "MPEG-2" }
        );

        await context.AudioCodecs.AddRangeAsync(
            new AudioCodec { Title = "Dolby Atmos" },
            new AudioCodec { Title = "DTS:X" },
            new AudioCodec { Title = "Dolby TrueHD" },
            new AudioCodec { Title = "DTS-HD Master Audio" },
            new AudioCodec { Title = "DTS-HD High Resolution" },
            new AudioCodec { Title = "LPCM" },
            new AudioCodec { Title = "Dolby Digital Plus (E-AC-3)" },
            new AudioCodec { Title = "Dolby Digital (AC-3)" },
            new AudioCodec { Title = "DTS" },
            new AudioCodec { Title = "FLAC" },
            new AudioCodec { Title = "AAC" }
        );

        await context.ChannelLayouts.AddRangeAsync(
            new ChannelLayout { Title = "7.1.4" },
            new ChannelLayout { Title = "5.1.2" },
            new ChannelLayout { Title = "7.1" },
            new ChannelLayout { Title = "6.1" },
            new ChannelLayout { Title = "5.1" },
            new ChannelLayout { Title = "4.0" },
            new ChannelLayout { Title = "2.1" },
            new ChannelLayout { Title = "2.0 (Stereo)" },
            new ChannelLayout { Title = "1.0 (Mono)" }
        );

        await context.AudioTypes.AddRangeAsync(
            new AudioType { Title = "Original" },
            new AudioType { Title = "Dubbing (Pro)" },
            new AudioType { Title = "Voiceover (MVO)" },
            new AudioType { Title = "Voiceover (DVO)" },
            new AudioType { Title = "Voiceover (AVO)" },
            new AudioType { Title = "Commentary" }
        );

        await context.SubtitleFormats.AddRangeAsync(
            new SubtitleFormat { Title = "PGS (SUP)" },
            new SubtitleFormat { Title = "SRT" },
            new SubtitleFormat { Title = "ASS/SSA" },
            new SubtitleFormat { Title = "VobSub (IDX/SUB)" }
        );

        await context.Genres.AddRangeAsync(
            new Genre { Title = "Action" },
            new Genre { Title = "Adventure" },
            new Genre { Title = "Sci-Fi" },
            new Genre { Title = "Fantasy" },
            new Genre { Title = "Thriller" },
            new Genre { Title = "Horror" },
            new Genre { Title = "Mystery" },
            new Genre { Title = "Crime" },
            new Genre { Title = "Drama" },
            new Genre { Title = "Comedy" },
            new Genre { Title = "Romance" },
            new Genre { Title = "Animation" },
            new Genre { Title = "Family" },
            new Genre { Title = "History" },
            new Genre { Title = "War" },
            new Genre { Title = "Biography" },
            new Genre { Title = "Documentary" },
            new Genre { Title = "Music" },
            new Genre { Title = "Western" }
        );

        await context.Editions.AddRangeAsync(
            new Edition { Title = "Theatrical Cut" },
            new Edition { Title = "Director's Cut" },
            new Edition { Title = "Extended Cut" },
            new Edition { Title = "Unrated Cut" },
            new Edition { Title = "IMAX Edition" },
            new Edition { Title = "Remastered" },
            new Edition { Title = "Ultimate Edition" }
        );

        await context.StorageDrives.AddRangeAsync(
            new StorageDrive { Title = "Archive HDD 1", RootPath = @"D:\Movies" },
            new StorageDrive { Title = "Archive HDD 2", RootPath = @"E:\Movies" }
        );

        await context.SaveChangesAsync();

        if (await context.Movies.AnyAsync())
            return;

        var drive = await context.StorageDrives.FirstAsync(d => d.RootPath == @"D:\Movies");
        var edition = await context.Editions.FirstAsync(e => e.Title == "Theatrical Cut");
        var res4K = await context.VideoResolutions.FirstAsync(r => r.Title == "4K UHD (2160p)");
        var hevc = await context.VideoCodecs.FirstAsync(c => c.Title == "HEVC (H.265)");

        var langEng = await context.Languages.FirstAsync(l => l.Code == "eng");
        var langRus = await context.Languages.FirstAsync(l => l.Code == "rus");

        var atmos = await context.AudioCodecs.FirstAsync(c => c.Title == "Dolby Atmos");
        var ch714 = await context.ChannelLayouts.FirstAsync(c => c.Title == "7.1.4");
        var ac3 = await context.AudioCodecs.FirstAsync(c => c.Title == "Dolby Digital (AC-3)");
        var ch51 = await context.ChannelLayouts.FirstAsync(c => c.Title == "5.1");

        var audioOrig = await context.AudioTypes.FirstAsync(t => t.Title == "Original");
        var audioDub = await context.AudioTypes.FirstAsync(t => t.Title == "Dubbing (Pro)");

        var formatPgs = await context.SubtitleFormats.FirstAsync(f => f.Title == "PGS (SUP)");

        var genreSciFi = await context.Genres.FirstAsync(g => g.Title == "Sci-Fi");
        var genreAdventure = await context.Genres.FirstAsync(g => g.Title == "Adventure");

        var director = new Person { Id = Guid.NewGuid(), FirstName = "Denis", LastName = "Villeneuve" };
        var actor = new Person { Id = Guid.NewGuid(), FirstName = "Timothée", LastName = "Chalamet" };
        await context.Persons.AddRangeAsync(director, actor);

        var franchise = new Franchise { Title = "Dune Collection" };
        await context.Franchises.AddAsync(franchise);

        var movie = new Movie
        {
            Id = Guid.NewGuid(),
            Title = "Дюна",
            OriginalTitle = "Dune: Part One",
            Description = "Наследник знаменитого дома Атрейдесов отправляется на одну из самых опасных планет во Вселенной — Арракис.",
            Release = new DateTime(2021, 9, 16),
            DurationMinutes = 155,
            RelativePath = @"Dune (2021)\Dune.2021.UHD.BDRemux.mkv",
            FileSizeBytes = 80_530_636_800,
            StorageDriveId = drive.Id,
            EditionId = edition.Id,

            TechSpec = new TechSpec
            {
                VideoResolutionId = res4K.Id,
                VideoCodecId = hevc.Id,
                VideoBitrateMbps = 65.5m,
                HdrFormat = 1 
            }
        };
        await context.Movies.AddAsync(movie);

        await context.MovieGenres.AddRangeAsync(
            new MovieGenre { MovieId = movie.Id, GenreId = genreSciFi.Id },
            new MovieGenre { MovieId = movie.Id, GenreId = genreAdventure.Id }
        );

        await context.MovieFranchises.AddAsync(
            new MovieFranchise { MovieId = movie.Id, FranchiseId = franchise.Id }
        );

        await context.MovieCrews.AddRangeAsync(
            new MovieCrew { MovieId = movie.Id, PersonId = director.Id, Role = 1 },
            new MovieCrew { MovieId = movie.Id, PersonId = actor.Id, Role = 2 }
        );


        await context.AudioTracks.AddRangeAsync(
            new AudioTrack
            {
                Id = Guid.NewGuid(),
                MovieId = movie.Id,
                LanguageId = langEng.Id,
                AudioTypeId = audioOrig.Id,
                CodecId = atmos.Id,
                ChannelLayoutId = ch714.Id,
                BitrateKbps = 4500
            },
            new AudioTrack
            {
                Id = Guid.NewGuid(),
                MovieId = movie.Id,
                LanguageId = langRus.Id,
                AudioTypeId = audioDub.Id,
                CodecId = ac3.Id,
                ChannelLayoutId = ch51.Id,
                BitrateKbps = 640
            }
        );

        await context.SubtitleTracks.AddRangeAsync(
            new SubtitleTrack
            {
                Id = Guid.NewGuid(),
                MovieId = movie.Id,
                LanguageId = langRus.Id,
                SubtitleFormatId = formatPgs.Id,
                IsForced = true,
                IsSdh = false
            }
        );

        await context.SaveChangesAsync();
    }
}
