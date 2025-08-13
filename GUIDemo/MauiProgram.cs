using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

namespace GUIDemo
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
                    // Registriere alle Schriftarten
                    fonts.AddFont("ahronbd.ttf", "AharoniBold");
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("segoeuithibd.ttf", "SegoeUIThinBold");
                    fonts.AddFont("segoeuithis.ttf", "SegoeUIThin");
                    fonts.AddFont("segoeuithisi.ttf", "SegoeUIThinItalic");
                    fonts.AddFont("segoeuithisz.ttf", "SegoeUIThinSemibold");
                });

            return builder.Build();
        }
    }
}
