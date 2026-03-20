using System;
using System.Collections.Generic;
using System.Text;
using WallpaperApp.Domain.Entities;
using WallpaperApp.Domain.Interfaces;

namespace WallpaperApp.Application.Services;

public class WallpaperService
{
    private readonly IWallpaperRepository _repository;

    public WallpaperService(IWallpaperRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Wallpaper>> SearchWallpapersAsync(string query, int page = 1, int perPage = 30)
    {
        return await _repository.SearchAsync(query, page, perPage);
    }
}