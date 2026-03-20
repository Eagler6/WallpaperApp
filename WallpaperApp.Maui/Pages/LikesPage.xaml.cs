using WallpaperApp.Domain.Entities;

namespace WallpaperApp.Maui.Pages;

public partial class LikesPage : ContentPage
{
    public LikesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext == null)
        {
            try
            {
                var vm = App.Services.GetService<ViewModels.LikesViewModel>();
                if (vm != null)
                    BindingContext = vm;
            }
            catch { }
        }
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
        Wallpaper? wallpaper = null;
        if (sender is VisualElement ve && ve.BindingContext is Wallpaper w)
            wallpaper = w;
        else if (sender is Frame f && f.BindingContext is Wallpaper wf)
            wallpaper = wf;

        if (wallpaper == null) return;

        var detail = new Pages.ImageDetailPage(wallpaper);
        await Navigation.PushAsync(detail);
    }
}
