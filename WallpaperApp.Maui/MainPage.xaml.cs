using WallpaperApp.Domain.Entities;
using WallpaperApp.Maui.ViewModels;
using WallpaperApp.Maui.Pages;
using System.Linq;

namespace WallpaperApp.Maui
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            // Delay resolving the ViewModel until appearing to avoid DI timing issues
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext == null)
            {
                try
                {
                    var vm = App.Services.GetService<MainViewModel>();
                    if (vm != null)
                        BindingContext = vm;
                }
                catch { }
            }
        }
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
        private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var wallpaper = e.CurrentSelection.FirstOrDefault() as Wallpaper;

            if (wallpaper == null)
                return;

            var detail = new ImageDetailPage(wallpaper);
            await Navigation.PushAsync(detail);

            if (sender is CollectionView cv)
            {
                cv.SelectedItem = null;
            }
        }

        private async void OnItemTapped(object sender, EventArgs e)
        {
            Wallpaper? wallpaper = null;
            if (sender is VisualElement ve && ve.BindingContext is Wallpaper w)
                wallpaper = w;
            else if (sender is Frame f && f.BindingContext is Wallpaper wf)
                wallpaper = wf;

            if (wallpaper == null)
                return;

            var detail = new ImageDetailPage(wallpaper);
            await Navigation.PushAsync(detail);
        }

        private async void OnRemainingItemsThresholdReached(object sender, EventArgs e)
        {
            if (BindingContext is MainViewModel vm)
            {
                await vm.LoadMore();
            }
        }

        
    }
}
