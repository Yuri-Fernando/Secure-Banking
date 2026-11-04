using MauiSecureBanking.Services;
using MauiSecureBanking.ViewModels;
using MauiSecureBanking.Views;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Storage;

namespace MauiSecureBanking;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Platform-specific handler customization: removes the native Entry underline/border.
        EntryHandler.Mapper.AppendToMapping("BankingEntryStyle", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif IOS
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
        });

        builder.Services.AddSingleton<IBankingService, DemoBankingService>();
        builder.Services.AddSingleton<ITokenVault>(_ => new SecureStorageTokenVault(SecureStorage.Default));
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<App>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
