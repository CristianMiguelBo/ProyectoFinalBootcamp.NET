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
    }
}