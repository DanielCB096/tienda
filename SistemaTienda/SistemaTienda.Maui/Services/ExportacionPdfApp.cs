using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;

namespace SistemaTienda.Maui.Services;

/// <summary>
/// PDF generado localmente. En Windows lo guarda en Descargas; en Android lo comparte.
/// Devuelve la ruta guardada cuando el usuario debe saber dónde quedó.
/// </summary>
public static class ExportacionPdfApp
{
    public static async Task<string?> ExportarAsync(string nombreArchivo, byte[] contenido)
    {
        var ruta = Path.Combine(FileSystem.CacheDirectory, nombreArchivo);
        await File.WriteAllBytesAsync(ruta, contenido);

#if WINDOWS
        var destino = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", nombreArchivo);
        Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
        File.Copy(ruta, destino, overwrite: true);
        return destino;
#else
        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Exportar PDF",
            File = new ShareFile(ruta, "application/pdf")
        });
        return null;
#endif
    }
}
