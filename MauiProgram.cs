using CommunityToolkit.Maui;
using oxandoGeraetePool.Services;

namespace oxandoGeraetePool;

public static partial class MauiProgram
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


        PlatformRegistration.RegisterPlatformServices(builder.Services);


        var app = builder.Build();

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IDatabaseService>();
        db.InitializeAsync().GetAwaiter().GetResult();

        return app;
    }
}





