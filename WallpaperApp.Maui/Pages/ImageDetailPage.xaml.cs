using System;
using System.IO;
using System.Net.Http;
using System.ComponentModel;
using Microsoft.Maui.Storage;
using WallpaperApp.Domain.Entities;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui;

namespace WallpaperApp.Maui.Pages;

public partial class ImageDetailPage : ContentPage
{
    public ImageDetailPage()
    {
        InitializeComponent();
    }

    // Convenience ctor used by code to pass the selected wallpaper
    public ImageDetailPage(Wallpaper wallpaper) : this()
    {
        BindingContext = wallpaper;
    }

    double currentScale = 1;
    double startScale = 1;
    double xOffset = 0;
    double yOffset = 0;

    private void OnImagePinchUpdated(object sender, PinchGestureUpdatedEventArgs e)
    {
        if (DetailImage == null)
            return;

        if (e.Status == GestureStatus.Started)
        {
            startScale = DetailImage.Scale;
            DetailImage.AnchorX = 0;
            DetailImage.AnchorY = 0;
        }
        else if (e.Status == GestureStatus.Running)
        {
            var current = startScale * e.Scale;
            current = Math.Max(1, Math.Min(current, 4));
            DetailImage.Scale = current;

            double containerW = (ImageContainer?.Width) ?? Width;
            double containerH = (ImageContainer?.Height) ?? Height;
            double scaledW = DetailImage.Width * current;
            double scaledH = DetailImage.Height * current;

            double targetX = xOffset + (e.ScaleOrigin.X - 0.5) * DetailImage.Width * (current - startScale);
            double targetY = yOffset + (e.ScaleOrigin.Y - 0.5) * DetailImage.Height * (current - startScale);

            double maxTransX = Math.Max(0, (scaledW - containerW) / 2);
            double maxTransY = Math.Max(0, (scaledH - containerH) / 2);

            DetailImage.TranslationX = Math.Min(Math.Max(targetX, -maxTransX), maxTransX);
            DetailImage.TranslationY = Math.Min(Math.Max(targetY, -maxTransY), maxTransY);
        }
        else if (e.Status == GestureStatus.Completed)
        {
            xOffset = DetailImage.TranslationX;
            yOffset = DetailImage.TranslationY;
            currentScale = DetailImage.Scale;

            if (currentScale <= 1)
            {
                DetailImage.Scale = 1;
                DetailImage.TranslationX = 0;
                DetailImage.TranslationY = 0;
                xOffset = yOffset = 0;
                startScale = currentScale = 1;
            }
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Ensure image starts fitted and centered
        if (DetailImage != null)
        {
            DetailImage.Scale = 1;
            DetailImage.TranslationX = 0;
            DetailImage.TranslationY = 0;

            if (BindingContext is Wallpaper wp)
            {
                try
                {
                    var url = !string.IsNullOrWhiteSpace(wp.FullImageUrl) ? wp.FullImageUrl : wp.ImageUrl;
                    if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
                    {
                        DetailImage.Source = ImageSource.FromUri(uri);
                    }
                }
                catch { }

                UpdateLikeButtonState(wp);
                wp.PropertyChanged -= Wallpaper_PropertyChanged;
                wp.PropertyChanged += Wallpaper_PropertyChanged;
            }
        }

        xOffset = yOffset = 0;
        startScale = currentScale = 1;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is Wallpaper wp)
            wp.PropertyChanged -= Wallpaper_PropertyChanged;
    }

    private void Wallpaper_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Wallpaper.IsLiked) && sender is Wallpaper wp)
        {
            MainThread.BeginInvokeOnMainThread(() => UpdateLikeButtonState(wp));
        }
    }

    void AdjustImageToContainer()
    {
        if (DetailImage == null || ImageContainer == null)
            return;
        // Ensure the image control matches the container's available width so AspectFit displays the whole image.
        // Compute the scaled height from the wallpaper's original aspect ratio so the ScrollView can scroll vertically
        var containerW = ImageContainer.Width;
        var containerH = ImageContainer.Height;
        if (containerW > 0)
        {
            double targetW = containerW;
            double targetH = containerH;

            if (BindingContext is Wallpaper wp && wp.Width > 0 && wp.Height > 0)
            {
                var aspect = wp.Height / (double)wp.Width;
                targetH = targetW * aspect;
            }

            // Apply computed size so AspectFit renders the full image scaled to the page width.
            DetailImage.WidthRequest = targetW;
            DetailImage.HeightRequest = targetH;

            // Make the image align at the top so the ScrollView reveals the bottom when scrolled
            DetailImage.HorizontalOptions = LayoutOptions.Center;
            DetailImage.VerticalOptions = LayoutOptions.Start;

            // reset transforms
            DetailImage.Scale = 1;
            DetailImage.TranslationX = 0;
            DetailImage.TranslationY = 0;
            xOffset = yOffset = 0;
            startScale = currentScale = 1;
        }
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (ImageContainer != null)
        {
            ImageContainer.SizeChanged -= ImageContainer_SizeChanged;
            ImageContainer.SizeChanged += ImageContainer_SizeChanged;
        }
    }

    private void ImageContainer_SizeChanged(object? sender, EventArgs e)
    {
        AdjustImageToContainer();
    }

    private async void OnOpenInBrowserClicked(object sender, EventArgs e)
    {
        if (BindingContext is Wallpaper wp && Uri.TryCreate(wp.ImageUrl, UriKind.Absolute, out var uri))
            await Launcher.OpenAsync(uri);
    }

    private async void OnDownloadClicked(object sender, EventArgs e)
    {
        if (!(BindingContext is Wallpaper wp))
        {
            await DisplayAlertAsync("Error", "No image to download.", "OK");
            return;
        }

        var url = !string.IsNullOrWhiteSpace(wp.FullImageUrl) ? wp.FullImageUrl : wp.ImageUrl;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            await DisplayAlertAsync("Error", "Invalid image URL.", "OK");
            return;
        }

        try
        {
            using var client = new HttpClient();
            var bytes = await client.GetByteArrayAsync(uri);

            var ext = Path.GetExtension(uri.LocalPath);
            if (string.IsNullOrWhiteSpace(ext)) ext = ".jpg";
            var fileName = string.IsNullOrWhiteSpace(wp.Id) ? Guid.NewGuid().ToString() + ext : wp.Id + ext;

            var tempPath = Path.Combine(FileSystem.CacheDirectory, fileName);
            await File.WriteAllBytesAsync(tempPath, bytes);
#if WINDOWS
            try
            {
                // Create the WinRT FileSavePicker and attach to the current window
                var picker = new Windows.Storage.Pickers.FileSavePicker();
                picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.PicturesLibrary;
                picker.DefaultFileExtension = Path.GetExtension(tempPath);
                picker.SuggestedFileName = Path.GetFileNameWithoutExtension(tempPath);
                picker.FileTypeChoices.Add("Image", new System.Collections.Generic.List<string> { ".jpg", ".png", ".jpeg" });

                // Get native window handle for the current MAUI window and initialize the picker
                try
                {
                    var mauiWindow = Microsoft.Maui.Controls.Application.Current?.Windows?[0];
                    var nativeWindow = mauiWindow?.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
                    if (nativeWindow != null)
                    {
                        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
                        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
                    }
                }
                catch { }

                var storageFile = await picker.PickSaveFileAsync();
                if (storageFile != null)
                {
                    await Windows.Storage.FileIO.WriteBytesAsync(storageFile, bytes);
                    await DisplayAlertAsync("Downloaded", $"Saved to: {storageFile.Path}", "OK");
                }
                else
                {
                    // user cancelled
                }
            }
            catch (Exception ex)
            {
                // Fallback to share UI if something goes wrong
                try
                {
                    var request = new ShareFileRequest
                    {
                        Title = "Save image",
                        File = new ShareFile(tempPath)
                    };

                    await Share.RequestAsync(request);
                }
                catch { }
                await DisplayAlertAsync("Downloaded", $"Saved to temporary file: {tempPath}\nError: {ex.Message}", "OK");
            }
#elif ANDROID
            try
            {
                // Use Android DownloadManager
                try
                {
                    var context = Android.App.Application.Context;
                    var dm = (Android.App.DownloadManager)context.GetSystemService(Android.Content.Context.DownloadService);
                    var request = new Android.App.DownloadManager.Request(Android.Net.Uri.Parse(uri.ToString()));
                    request.SetTitle(fileName);
                    request.SetDescription("Downloading image");
                    request.SetNotificationVisibility(Android.App.DownloadVisibility.VisibleNotifyCompleted);
                    request.SetDestinationInExternalPublicDir(Android.OS.Environment.DirectoryDownloads, fileName);
                    dm.Enqueue(request);
                    await DisplayAlertAsync("Download started", "The image is being downloaded to your Downloads folder.", "OK");
                }
                catch (Exception ex)
                {
                    // If DownloadManager failed
                    var req = new ShareFileRequest { Title = "Save image", File = new ShareFile(tempPath) };
                    await Share.RequestAsync(req);
                    await DisplayAlertAsync("Notice", "Download failed using DownloadManager; opened share UI instead.", "OK");
                }
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Downloaded", $"Saved to temporary file: {tempPath}", "OK");
            }
#else
            try
            {
                var request = new ShareFileRequest
                {
                    Title = "Save image",
                    File = new ShareFile(tempPath)
                };

                await Share.RequestAsync(request);
            }
            catch (Exception)
            {
                // Fallback: inform user where the file is stored in app cache
                await DisplayAlertAsync("Downloaded", $"Saved to temporary file: {tempPath}", "OK");
            }
#endif
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Download failed", ex.Message, "OK");
        }
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        if (Navigation.ModalStack.Contains(this))
            await Navigation.PopModalAsync();
        else
            await Navigation.PopAsync();
    }

    private async void OnSetAsBackgroundClicked(object sender, EventArgs e)
    {
        if (!(BindingContext is Wallpaper wp))
        {
            await DisplayAlertAsync("Error", "No image to set as background.", "OK");
            return;
        }

        var url = !string.IsNullOrWhiteSpace(wp.FullImageUrl) ? wp.FullImageUrl : wp.ImageUrl;
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            await DisplayAlertAsync("Error", "Invalid image URL.", "OK");
            return;
        }

#if ANDROID
        try
        {
            using var client = new HttpClient();
            var bytes = await client.GetByteArrayAsync(uri);
            var bitmap = Android.Graphics.BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length);
            if (bitmap == null)
            {
                await DisplayAlertAsync("Error", "Failed to decode image.", "OK");
                return;
            }

            var context = Android.App.Application.Context;
            var wm = Android.App.WallpaperManager.GetInstance(context);
            wm.SetBitmap(bitmap);

            bitmap.Recycle();
            bitmap.Dispose();

            await DisplayAlertAsync("Success", "Wallpaper has been set.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Failed to set wallpaper: " + ex.Message, "OK");
        }
#else
        await DisplayAlertAsync("Not supported", "Setting wallpaper is only supported on Android in this build.", "OK");
#endif
    }

    private void UpdateLikeButtonState(Wallpaper wp)
    {

    }


    private void OnDetailHeartTapped(object sender, EventArgs e)
    {
        if (!(BindingContext is Wallpaper wp)) return;

        wp.IsLiked = !wp.IsLiked;

        var likesVm = App.Services.GetService<ViewModels.LikesViewModel>();
        if (likesVm != null)
        {
            if (wp.IsLiked)
                likesVm.AddLike(wp);
            else
                likesVm.RemoveLike(wp);
        }
    }
}
