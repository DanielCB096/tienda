using System.Text;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;

namespace SistemaTienda.Maui.Services;

/// <summary>
/// Escribe un CSV UTF-8 con BOM. En Windows lo guarda en Descargas; en Android lo
/// comparte. Devuelve la ruta guardada cuando el usuario debe saber dónde quedó.
/// </summary>
public static class ExportacionCsvApp
{
    public static async Task<string?> ExportarAsync(string nombreArchivo, string contenido)
    {
        var ruta = Path.Combine(FileSystem.CacheDirectory, nombreArchivo);
        await File.WriteAllTextAsync(ruta, contenido, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

#if WINDOWS
        var destino = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", nombreArchivo);
        Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
        File.Copy(ruta, destino, overwrite: true);
        return destino;
#else
        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Exportar CSV",
            File = new ShareFile(ruta, "text/csv")
        });
        return null;
#endif
    }
}
