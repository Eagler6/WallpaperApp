using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using WallpaperApp.Domain.Entities;
using WallpaperApp.Maui.Facades;

namespace WallpaperApp.Maui.ViewModels;

public class BrowseViewModel
{
    private readonly IWallpaperFacade _facade;

    public ObservableCollection<Wallpaper> Wallpapers { get; } = new();
    public ICommand ToggleLikeCommand { get; }

    private int _currentPage = 1;
    private const int _pageSize = 30;
    private bool _isLoading = false;

    private static readonly string[] _queries = new[]
    {
        "nature", "landscape", "mountains", "ocean", "forest", "city", "animals", "river", "flowers", "stars", "sunset", "sunrise", "cars"
    };

    private readonly Random _rng = new();

    public ICommand LoadMoreCommand { get; }

    public BrowseViewModel(IWallpaperFacade facade)
    {
        _facade = facade;
        LoadMoreCommand = new Command(async () => await LoadMore());
        ToggleLikeCommand = new Command<Wallpaper>(wp => _facade.ToggleLike(wp));
    }

    public async Task LoadInitial()
    {
        if (_isLoading) return;
        _currentPage = 1;
        Wallpapers.Clear();
        await LoadMore();
    }

    public async Task LoadMore()
    {
        if (_isLoading) return;
        _isLoading = true;

        var query = _queries[_rng.Next(_queries.Length)];
        var results = (await _facade.SearchWallpapersAsync(query, _currentPage, _pageSize)).ToList();

        foreach (var w in results)
            Wallpapers.Add(w);

        _currentPage++;
        _isLoading = false;
    }
}
