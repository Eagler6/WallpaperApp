using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;

namespace WallpaperApp.Maui;

public partial class App : Microsoft.Maui.Controls.Application
{
    public App(AppShell appShell)
    {
        InitializeComponent();
            // Register converters and other resources
            if (!Resources.ContainsKey("BoolToHeartConverter"))
                Resources.Add("BoolToHeartConverter", new Converters.BoolToHeartConverter());
        MainPage = appShell;
    }

    protected override void OnStart()
    {
        base.OnStart();
        // Force dark theme for Android
        try
        {
            this.UserAppTheme = AppTheme.Dark;
        }
        catch { }
    }

    public static IServiceProvider Services { get; internal set; } = null!;
}
