using SistemaMaestro.Core.Health;
using SistemaTienda.Application.Services;
using SistemaTienda.Infrastructure;

namespace SistemaTienda.Tests;

public sealed class SaludServiceTests
{
    [Fact]
    public void EscribeReporteConLicenciaYRespaldo()
    {
        using var bd = new BaseDatosPrueba();
        bd.ConfigurarTienda();
        var licencia = new LicenciaService(bd.Db, LicenciaPublica.Pem);
        licencia.Iniciar();
        RespaldoLocal.Crear(bd.Ruta, bd.Db.DirectorioRespaldos, "prueba");

        var publicado = Path.Combine(Path.GetDirectoryName(bd.Ruta) ?? ".", "panel-" + Guid.NewGuid().ToString("N"));
        var servicio = new SaludService(bd.Db, licencia, publicado);
        var reporte = servicio.Escribir();

        Assert.True(File.Exists(servicio.RutaReporte));
        Assert.Equal("posale", reporte.Product);
        Assert.Equal(Migraciones.VersionActual, reporte.SchemaVersion);
        Assert.Equal("Prueba", reporte.License!.Level);
        Assert.NotNull(reporte.LastBackup);
        Assert.Equal(64, reporte.LastBackup!.Sha256.Length);
        Assert.True(reporte.LastBackup.Verified);
        Assert.True(File.Exists(Path.Combine(publicado, "posale.json")));

        var leido = HealthCodec.ReadFile(servicio.RutaReporte);
        Assert.True(leido.IsValid, leido.Error);
    }

    [Fact]
    public void SinRespaldo_ReportaAviso()
    {
        using var bd = new BaseDatosPrueba();
        bd.ConfigurarTienda();
        var licencia = new LicenciaService(bd.Db, LicenciaPublica.Pem);
        licencia.Iniciar();

        var reporte = new SaludService(bd.Db, licencia).Escribir();

        Assert.Null(reporte.LastBackup);
        Assert.Contains(reporte.Warnings, w => w.Contains("respaldo", StringComparison.OrdinalIgnoreCase));
    }
}
