using CommunityToolkit.Maui;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;


namespace oxandoGeraetePool;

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
            });

        QuestPDF.Settings.License = LicenseType.Community; // free community license


        return builder.Build();
    }
}
