using System;
using System.Collections.Generic;
using System.Text;
using WallpaperApp.Domain.Entities;

namespace WallpaperApp.Domain.Interfaces
{
    public interface IWallpaperRepository
    {
        Task<IEnumerable<Wallpaper>> SearchAsync(string query, int page = 1, int perPage = 30);
    }
}
