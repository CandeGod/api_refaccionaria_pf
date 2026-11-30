using Microsoft.Extensions.DependencyInjection;
using RefaccionariaApp.Vistas;

namespace RefaccionariaApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>().ConfigureFonts(f =>
        {
            f.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            f.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        });

#if ANDROID
        const string url = "http://10.0.2.2:8080/api/";
#else
        const string url = "http://localhost:8080/api/";
#endif

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(url),
            Timeout = TimeSpan.FromSeconds(25)
        });

        builder.Services.AddSingleton<TiendaApi>();
        builder.Services.AddTransient<CatalogoVM>();
        builder.Services.AddTransient<CatalogoPage>();

        return builder.Build();
    }
}