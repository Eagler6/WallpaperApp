using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace WallpaperApp.Domain.Entities;

public class Wallpaper : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    void Raise([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string Id { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    // Higher-resolution URL (e.g. Unsplash 'full') for detail view
    public string FullImageUrl { get; set; } = string.Empty;

    public int Width { get; set; }

    public int Height { get; set; }

    public int Likes { get; set; }

    private bool _isLiked;
    public bool IsLiked
    {
        get => _isLiked;
        set
        {
            if (_isLiked == value) return;
            _isLiked = value;
            Raise();
        }
    }

    public bool Is4K()
    {
        return Width >= 3840;
    }
}
