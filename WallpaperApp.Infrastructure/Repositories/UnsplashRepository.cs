using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using WallpaperApp.Contracts.Dtos;
using WallpaperApp.Domain.Entities;
using WallpaperApp.Domain.Interfaces;

namespace WallpaperApp.Infrastructure.Repositories;

public class UnsplashRepository : IWallpaperRepository
{
    private readonly HttpClient _httpClient;

    public UnsplashRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Wallpaper>> SearchAsync(string query, int page = 1, int perPage = 30)
    {
        var encoded = Uri.EscapeDataString(query ?? string.Empty);
        var response = await _httpClient.GetAsync($"search/photos?query={encoded}&page={page}&per_page={perPage}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<UnsplashResponse>(json);

        if (result == null || result.Results == null)
            return Enumerable.Empty<Wallpaper>();

        return result.Results.Select(photo => new Wallpaper
        {
            Id = photo.Id,
            ImageUrl = photo.Urls.Regular,
            FullImageUrl = photo.Urls.Full,
            Width = photo.Width,
            Height = photo.Height,
            Likes = photo.Likes
        });
    }
}