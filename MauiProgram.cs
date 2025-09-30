using MauiHybridBiometria2025.Interfaces;
#if ANDROID
using MauiHybridBiometria2025.Platforms.Android.Services;
#endif
using Microsoft.Extensions.Logging;
using Radzen;

namespace MauiHybridBiometria2025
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
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddRadzenComponents();
#if ANDROID
            builder.Services.AddSingleton<IBiometriaService, BiometriaService>();
#endif

            return builder.Build();
        }
    }
}
