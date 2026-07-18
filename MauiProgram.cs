using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Notestation.Services;

namespace Notestation
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("cy-grotesk-wide-bold.ttf", "CyGroteskWideBold");
                    fonts.AddFont("LeagueSpartan-VariableFont_wght.tff", "LeagueSpartan");
                    fonts.AddFont("MaterialIconsRound-Regular.otf", "MaterialIcons");
                    fonts.AddFont("MaterialSymbolsRounded_Filled-Bold.ttf", "MaterialIconsNew");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}