using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using WallpaperApp.Application.Services;
using WallpaperApp.Domain.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace WallpaperApp.Maui.ViewModels;

public class MainViewModel
{
    private readonly WallpaperService _service;
    private readonly LikesViewModel _likes;

    public ICommand ToggleLikeCommand { get; }

    public ObservableCollection<Wallpaper> Wallpapers { get; } = new();

    public string SearchQuery { get; set; }

    public ICommand SearchCommand { get; }
    public ICommand SelectWallpaperCommand { get; }
    public ICommand LoadMoreCommand { get; }

    private int _currentPage = 1;
    private const int _pageSize = 30;
    private bool _isLoading = false;
    private bool _hasMore = true;

    public MainViewModel(WallpaperService service)
    {
        _service = service;
        SearchCommand = new Command(async () => await Search());
        SelectWallpaperCommand = new Command<Wallpaper>(OnWallpaperSelected);
        LoadMoreCommand = new Command(async () => await LoadMore());
        _likes = App.Services.GetService<LikesViewModel>() ?? new LikesViewModel();
        ToggleLikeCommand = new Command<Wallpaper>(ToggleLike);
    }

    private void ToggleLike(Wallpaper wp)
    {
        if (wp == null) return;
        wp.IsLiked = !wp.IsLiked;
        if (wp.IsLiked)
            _likes.AddLike(wp);
        else
            _likes.RemoveLike(wp);
    }

    private async Task Search()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
            return;

        _currentPage = 1;
        _hasMore = true;
        Wallpapers.Clear();

        _isLoading = true;
        var results = (await _service.SearchWallpapersAsync(SearchQuery, _currentPage, _pageSize)).ToList();
        _isLoading = false;

        foreach (var wallpaper in results)
        {
            Wallpapers.Add(wallpaper);
        }

        _hasMore = results.Count == _pageSize;
    }

    public async Task LoadMore()
    {
        if (_isLoading || !_hasMore)
            return;

        if (string.IsNullOrWhiteSpace(SearchQuery))
            return;

        _isLoading = true;
        _currentPage++;

        var results = (await _service.SearchWallpapersAsync(SearchQuery, _currentPage, _pageSize)).ToList();

        foreach (var wallpaper in results)
        {
            Wallpapers.Add(wallpaper);
        }

        _hasMore = results.Count == _pageSize;
        _isLoading = false;
    }

    private void OnWallpaperSelected(Wallpaper wallpaper)
    {
        if (wallpaper == null)
            return;
    }
}