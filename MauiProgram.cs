using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace Notes;

public static class MauiProgram {

    public static MauiApp CreateMauiApp() {

        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        #if DEBUG
		builder.Logging.AddDebug();
        #endif

        #if ANDROID
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(
            "NoUnderline",
            (handler, view) => {

                handler.PlatformView.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            });

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping(
            "NoUnderline",
            (handler, view) => {

                handler.PlatformView.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            });

        Microsoft.Maui.Handlers.ToolbarHandler.Mapper.AppendToMapping(
            "CustomPadding",
            (handler, view) => {

                handler.PlatformView.SetPadding(12, 12, 12, 12);
            });
        #endif

        return builder.Build();
    }
}
