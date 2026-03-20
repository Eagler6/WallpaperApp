using Microsoft.Extensions.Logging;
using WallpaperApp.Domain.Interfaces;
using WallpaperApp.Infrastructure.Repositories;
using WallpaperApp.Application.Services;
using WallpaperApp.Maui.ViewModels;
using WallpaperApp.Maui.Facades;

namespace WallpaperApp.Maui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddHttpClient<IWallpaperRepository, UnsplashRepository>(client =>
            {
                client.BaseAddress = new Uri("https://api.unsplash.com/");
                client.DefaultRequestHeaders.Add("Authorization", "Client-ID G0LvW_oBxhrGJgOF5J2ihFDPcGuCARhs7UZWrQFEXs8");
            });

            builder.Services.AddScoped<WallpaperService>();
            builder.Services.AddScoped<MainViewModel>();
            builder.Services.AddScoped<MainPage>();
            builder.Services.AddScoped<BrowseViewModel>();
            builder.Services.AddScoped<Pages.BrowsePage>();
            builder.Services.AddSingleton<ViewModels.LikesViewModel>();
            builder.Services.AddSingleton<IWallpaperFacade, WallpaperFacade>();
            builder.Services.AddScoped<Pages.LikesPage>();
            builder.Services.AddSingleton<App>();
            builder.Services.AddSingleton<AppShell>();

            var mauiApp = builder.Build();
            App.Services = mauiApp.Services;
            return mauiApp;
        }
    }
}
