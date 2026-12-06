using Microsoft.Extensions.Logging;

namespace GameTracker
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
                    fonts.AddFont("Rajdhani-Regular.ttf", "RajdhaniRegular");
                    fonts.AddFont("Rajdhani-Bold.ttf", "RajdhaniBold");
                    fonts.AddFont("Montserrat-VariableFont_wght.ttf", "Montserrat");
                });

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<GameCollectionPage>();
            builder.Services.AddSingleton<GameCollectionPageViewModel>();
            builder.Services.AddSingleton<GameStatisticsPage>();
            builder.Services.AddSingleton<GameStatisticsPageViewModel>();
            builder.Services.AddSingleton<IGameDataBase, SQLiteGameDataBase>();

            builder.Services.AddTransient<EditGamePage>();
            builder.Services.AddTransient<EditGamePageViewModel>();
            builder.Services.AddTransient<ShareGamePage>();
            builder.Services.AddTransient<ShareGamePageViewModel>();
            builder.Services.AddTransient<AboutPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
