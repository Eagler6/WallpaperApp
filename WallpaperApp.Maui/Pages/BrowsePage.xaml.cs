using Microsoft.Extensions.DependencyInjection;
using WallpaperApp.Maui.ViewModels;
using WallpaperApp.Domain.Entities;
using System.Linq;

namespace WallpaperApp.Maui.Pages;

public partial class BrowsePage : ContentPage
{
    private BrowseViewModel? _vm;

    public BrowsePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_vm == null)
        {
            try
            {
                _vm = App.Services.GetRequiredService<BrowseViewModel>();
                BindingContext = _vm;
            }
            catch { }
        }

        // Kick off loading without blocking UI so the page renders immediately and loads progressively.
        if (_vm != null && !_vm.Wallpapers.Any())
            _ = _vm.LoadInitial();
    }

    private async void OnRemainingItemsThresholdReached(object sender, EventArgs e)
    {
        if (_vm != null)
            await _vm.LoadMore();
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var wallpaper = e.CurrentSelection.FirstOrDefault() as Wallpaper;
        if (wallpaper == null) return;

        var detail = new Pages.ImageDetailPage(wallpaper);
        await Navigation.PushAsync(detail);

        if (sender is CollectionView cv)
            cv.SelectedItem = null;
    }

    private async void OnItemTapped(object sender, EventArgs e)
    {
        // The tapped sender may be a GestureRecognizer attached to the Frame; get the BindingContext from the parent.
        Wallpaper? wallpaper = null;
        if (sender is VisualElement ve && ve.BindingContext is Wallpaper wp)
            wallpaper = wp;
        else if (sender is object && (sender as EventArgs) != null)
        {
            // try to walk up the visual tree from sender if possible
            if (sender is GestureRecognizer gr && gr.BindingContext is Wallpaper wp2)
                wallpaper = wp2;
        }

        // Fallback: try to use the selected item from collection view
        if (wallpaper == null && BrowseCollectionView?.SelectedItem is Wallpaper sel)
            wallpaper = sel;

        if (wallpaper == null) return;

        var detail = new Pages.ImageDetailPage(wallpaper);
        await Navigation.PushAsync(detail);
    }

    private void OnHeartTapped(object sender, EventArgs e)
    {
        Wallpaper? wp = null;
        // The heart is inside the Frame; get the BindingContext from the parent visual element
        if (sender is VisualElement ve && ve.BindingContext is Wallpaper w)
            wp = w;
        else if (sender is Image img && img.Parent is VisualElement p && p.BindingContext is Wallpaper w2)
            wp = w2;

        // If not found, try to locate from the gesture recognizer's attached view
        if (wp == null && sender is GestureRecognizer gr && gr.BindingContext is Wallpaper w3)
            wp = w3;

        if (wp == null) return;

        // Prefer using the viewmodel command so likes are managed consistently (facade handles likes)
        if (_vm != null && _vm.ToggleLikeCommand.CanExecute(wp))
        {
            _vm.ToggleLikeCommand.Execute(wp);
        }
    }
}
