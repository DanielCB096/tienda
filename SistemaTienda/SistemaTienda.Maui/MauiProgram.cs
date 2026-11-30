using Microsoft.Maui.Storage;
using Microsoft.Extensions.Logging;
using SistemaTienda.Application.Services;
using SistemaTienda.Infrastructure;
using SistemaTienda.Maui.Pages;
using SistemaTienda.Maui.Services;

namespace SistemaTienda.Maui;

public static class MauiProgram
{
	public static bool InstanciaDuplicada { get; private set; }

	public static MauiApp CreateMauiApp()
	{
		ManejadorErrores.Instalar();

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// En Android y Windows los datos de la app viven en el directorio privado
		// del usuario; nunca se comparten con otras aplicaciones.
		var rutaBaseDatos = Path.Combine(FileSystem.AppDataDirectory, "tienda.db");
		InstanciaDuplicada = !InstanciaUnica.Adquirir(rutaBaseDatos);

		builder.Services.AddSingleton(new DatabaseTools(rutaBaseDatos));
		builder.Services.AddSingleton<ConfiguracionService>();
		builder.Services.AddSingleton<InventoryService>();
		builder.Services.AddSingleton<VentaService>();
	builder.Services.AddSingleton<TicketEsperaService>();
		builder.Services.AddSingleton<TicketService>();
		builder.Services.AddSingleton<CorteCajaService>();
		builder.Services.AddSingleton<ReporteUtilidadService>();
		builder.Services.AddSingleton<RespaldoService>();
		builder.Services.AddSingleton<PaqueteSoporteService>();
		builder.Services.AddSingleton<BitacoraService>();
		builder.Services.AddSingleton<LicenciaService>();
        builder.Services.AddSingleton(provider => new SaludService(
            provider.GetRequiredService<DatabaseTools>(),
            provider.GetRequiredService<LicenciaService>(),
            OperatingSystem.IsWindows()
                ? SistemaMaestro.Core.Health.HealthPublisher.DefaultDirectory
                : Path.Combine(FileSystem.AppDataDirectory, "panel")));
		builder.Services.AddSingleton<SesionApp>();
		builder.Services.AddSingleton<NavegacionApp>();
		builder.Services.AddSingleton<BloqueoSesion>();
		builder.Services.AddSingleton<ArranqueApp>();

		builder.Services.AddTransient<ConfiguracionInicialPage>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<PrincipalPage>();
		builder.Services.AddTransient<InicioPage>();
		builder.Services.AddTransient<PosPage>();
		builder.Services.AddTransient<InventarioPage>();
		builder.Services.AddTransient<VentasPage>();
		builder.Services.AddTransient<ClientesPage>();
		builder.Services.AddTransient<ProveedoresPage>();
		builder.Services.AddTransient<GastosPage>();
		builder.Services.AddTransient<CajaPage>();
		builder.Services.AddTransient<ReportesPage>();
		builder.Services.AddTransient<AjustesPage>();
		builder.Services.AddTransient<BloqueoPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
