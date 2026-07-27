using Microsoft.EntityFrameworkCore;
using OBB.Core.Interfaces;
using OBB.Core.Models;
using OBB.DAL.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Repositories;

public class MovieRepository : GenericRepository<Movie>, IMovieRepository
{
    public MovieRepository(ObbDbContext context) : base(context)
    {
    }

    public async Task<Movie?> GetMovieWithDetailsAsync(Guid id, bool trackChanges = false)
    {
        var query = trackChanges ? _dbSet : _dbSet.AsNoTracking();

        return await query
            .Include(m => m.Edition)
            .Include(m => m.StorageDrive)
            .Include(m => m.TechSpec)
                .ThenInclude(ts => ts.VideoResolution)
            .Include(m => m.TechSpec)
                .ThenInclude(ts => ts.VideoCodec)
            .Include(m => m.MovieGenres)
                .ThenInclude(mg => mg.Genre)
            .Include(m => m.MovieFranchises)
                .ThenInclude(mf => mf.Franchise)
            .Include(m => m.AudioTracks)
                .ThenInclude(at => at.Language)
            .Include(m => m.AudioTracks)
                .ThenInclude(at => at.Codec)
            .Include(m => m.AudioTracks)
                .ThenInclude(at => at.ChannelLayout)
            .Include(m => m.AudioTracks)
                .ThenInclude(at => at.AudioType)
            .Include(m => m.SubtitleTracks)
                .ThenInclude(st => st.Language)
            .Include(m => m.SubtitleTracks)
                .ThenInclude(st => st.SubtitleFormat)
            .Include(m => m.CrewMembers)
                .ThenInclude(mc => mc.Person)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Movie>> GetAllMoviesForCatalogAsync(bool trackChanges = false)
    {
        var query = trackChanges ? _dbSet : _dbSet.AsNoTracking();

        return await query
            .Include(m => m.Edition)
            .Include(m => m.TechSpec)
                .ThenInclude(ts => ts.VideoResolution)
            .Include(m => m.MovieGenres)
                .ThenInclude(mg => mg.Genre)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }
}
