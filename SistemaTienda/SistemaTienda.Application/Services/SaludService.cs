using SistemaMaestro.Core.Health;
using SistemaTienda.Core;
using SistemaTienda.Infrastructure;

namespace SistemaTienda.Application.Services;

/// <summary>
/// Escribe health.json junto a la base con producto, esquema, licencia y último
/// respaldo. Es el contrato que leerán soporte y el futuro panel del dueño.
/// </summary>
public sealed class SaludService
{
    private readonly DatabaseTools _db;
    private readonly LicenciaService _licencia;

    public SaludService(DatabaseTools db, LicenciaService licencia)
    {
        _db = db;
        _licencia = licencia;
    }

    public string RutaReporte =>
        Path.Combine(Path.GetDirectoryName(_db.RutaBaseDatos) ?? ".", "health.json");

    public HealthReport Escribir()
    {
        var estado = _licencia.ObtenerEstado();
        var warnings = new List<string>();

        BackupSummary backup = null;
        var ultimo = RespaldoLocal.Listar(_db.DirectorioRespaldos).FirstOrDefault();
        if (ultimo == null)
        {
            warnings.Add("Todavía no hay un respaldo.");
        }
        else
        {
            var verificado = !ultimo.Cifrado && RespaldoLocal.Verificar(ultimo.Ruta);
            backup = HealthCodec.DescribeBackup(ultimo.Ruta, verificado, ultimo.Fecha);
            if (ultimo.Cifrado)
                warnings.Add("El último respaldo está cifrado; verifícalo con su clave.");
            else if (!verificado)
                warnings.Add("El último respaldo no pasó la verificación de integridad.");
        }

        if (estado.MostrarAviso && !string.IsNullOrWhiteSpace(estado.Detalle))
            warnings.Add(estado.Detalle);

        var report = new HealthReport
        {
            Product = "posale",
            AppVersion = ManifiestoSistema.VersionDeEstaApp(),
            SchemaVersion = Migraciones.VersionActual,
            GeneratedAt = DateTimeOffset.Now,
            License = new LicenseSummary
            {
                HasLicense = estado.TieneLicencia,
                Level = estado.Nivel.ToString(),
                Customer = estado.Cliente ?? string.Empty,
                LicenseId = estado.LicenciaId ?? string.Empty,
                SupportUntil = estado.SoporteHasta.HasValue
                    ? DateOnly.FromDateTime(estado.SoporteHasta.Value)
                    : null,
                ShowWarning = estado.MostrarAviso
            },
            LastBackup = backup,
            Warnings = warnings
        };

        var directorio = Path.GetDirectoryName(Path.GetFullPath(RutaReporte));
        if (!string.IsNullOrWhiteSpace(directorio)) Directory.CreateDirectory(directorio);
        File.WriteAllText(RutaReporte, HealthCodec.Create(report));
        return report;
    }
}
