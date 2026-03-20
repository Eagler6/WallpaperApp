using System.Collections.ObjectModel;
using WallpaperApp.Domain.Entities;

namespace WallpaperApp.Maui.ViewModels;

public class LikesViewModel
{
    public ObservableCollection<Wallpaper> LikedWallpapers { get; } = new();

    public LikesViewModel()
    {
    }

    public void AddLike(Wallpaper wp)
    {
        if (wp == null) return;
        if (!LikedWallpapers.Contains(wp))
            LikedWallpapers.Add(wp);
    }

    public void RemoveLike(Wallpaper wp)
    {
        if (wp == null) return;
        if (LikedWallpapers.Contains(wp))
            LikedWallpapers.Remove(wp);
    }
}
