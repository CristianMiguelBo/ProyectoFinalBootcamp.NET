using Microsoft.AspNetCore.Mvc;

namespace DietNET.Tools
{
    public enum ImageFolder { Receta, Usuario }

    public class FilesHelper
    {

        [HttpPost]
        public static async Task<string> UploadImage(IFormFile imagen, ImageFolder carpeta = ImageFolder.Receta)
        {
            if (imagen == null || imagen.Length == 0 )
                return string.Empty;
            
            // Determinar subcarpeta según el tipo
            string carpetaNombre = carpeta switch
            {
                ImageFolder.Receta => "recetas",
                ImageFolder.Usuario => "usuarios"
            };

            // Carpeta donde se guardarán las imágenes
            var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "recursos", "uploads", carpetaNombre);

            // Crear carpeta si no existe
            if (!Directory.Exists(rutaCarpeta))
            {
                Directory.CreateDirectory(rutaCarpeta);
            }

            string extension = Path.GetExtension(imagen.FileName);
            if (string.IsNullOrWhiteSpace(extension))
            {
                // fallback si no hay extensión en el nombre del archivo
                extension = imagen.ContentType switch
                {
                    "image/jpeg" => ".jpg",
                    "image/png" => ".png",
                    "image/gif" => ".gif",
                    _ => ".png"
                };
            }

            // Nombre único para evitar colisiones
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

            // Guardar archivo
            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await imagen.CopyToAsync(stream);
            }

            // Ruta virtual relativa para usar en la vista
            return $"~/recursos/uploads/{carpetaNombre}/{nombreArchivo}";
        }

        public static Task<bool> DeleteImage(string rutaVirtual, ImageFolder carpeta = ImageFolder.Receta)
        {
            if (string.IsNullOrWhiteSpace(rutaVirtual))
                return Task.FromResult(false);

            // Determinar subcarpeta según el tipo
            string carpetaNombre = carpeta switch
            {
                ImageFolder.Receta => "recetas",
                ImageFolder.Usuario => "usuarios"
            };

            // Normalizar la ruta virtual y eliminar prefijos como "~/" o "/"
            var relative = rutaVirtual.Replace('\\', '/').Trim();
            if (relative.StartsWith("~/"))
                relative = relative.Substring(2);
            if (relative.StartsWith("/"))
                relative = relative.Substring(1);

            // Comprobar que la ruta apunta a la subcarpeta esperada para evitar borrados fuera de lugar
            var expectedPrefix = $"recursos/uploads/{carpetaNombre}/";
            if (!relative.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(false);

            // Obtener el nombre de archivo después del prefijo
            var fileName = relative.Substring(expectedPrefix.Length);

            // Seguridad: evitar rutas con .. u otros intentos de traversal
            if (fileName.Contains("..") || fileName.Contains('/') || fileName.Contains('\\') && fileName.IndexOfAny(new char[] { '/', '\\' }) >= 0 && Path.GetFileName(fileName) != fileName)
                return Task.FromResult(false);

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "recursos", "uploads", carpetaNombre, fileName);

            try
            {
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return Task.FromResult(true);
                }
                else
                {
                    return Task.FromResult(false);
                }
            }
            catch
            {
                // En caso de error (permisos, IO) devolver false; se puede ampliar para logging
                return Task.FromResult(false);
            }
        }
    }
}