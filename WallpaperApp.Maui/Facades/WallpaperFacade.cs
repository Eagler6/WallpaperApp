using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using WallpaperApp.Domain.Entities;
using WallpaperApp.Application.Services;
using WallpaperApp.Maui.ViewModels;

namespace WallpaperApp.Maui.Facades;

public interface IWallpaperFacade
{
    Task<IEnumerable<Wallpaper>> SearchWallpapersAsync(string query, int page = 1, int perPage = 30);
    void ToggleLike(Wallpaper wallpaper);
    ObservableCollection<Wallpaper> LikedWallpapers { get; }
}

public class WallpaperFacade : IWallpaperFacade
{
    private readonly IServiceProvider _services;
    private readonly LikesViewModel _likes;

    public WallpaperFacade(IServiceProvider services, LikesViewModel likes)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
        _likes = likes ?? throw new ArgumentNullException(nameof(likes));
    }

    public async Task<IEnumerable<Wallpaper>> SearchWallpapersAsync(string query, int page = 1, int perPage = 30)
    {
        using var scope = _services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<WallpaperService>();
        return await service.SearchWallpapersAsync(query, page, perPage);
    }

    public void ToggleLike(Wallpaper wallpaper)
    {
        if (wallpaper == null) return;

        wallpaper.IsLiked = !wallpaper.IsLiked;
        if (wallpaper.IsLiked)
            _likes.AddLike(wallpaper);
        else
            _likes.RemoveLike(wallpaper);
    }

    public ObservableCollection<Wallpaper> LikedWallpapers => _likes.LikedWallpapers;
}
