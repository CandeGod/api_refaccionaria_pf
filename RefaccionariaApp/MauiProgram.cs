using Microsoft.Extensions.DependencyInjection;
using RefaccionariaApp.Vistas;
using RefaccionariaApp.Simulacion;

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
		const string url = "http://192.168.1.20:8080/api/";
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

		builder.Services.AddSingleton<ISimulador, Simulador>();

		builder.Services.AddTransient<NuevoPedidoVM>();
		builder.Services.AddTransient<PedidosVM>();
		builder.Services.AddTransient<DetallePedidoVM>();

		builder.Services.AddTransient<NuevoPedidoPage>();
		builder.Services.AddTransient<PedidosPage>();
		builder.Services.AddTransient<DetallePedidoPage>();
		return builder.Build();
	}
}