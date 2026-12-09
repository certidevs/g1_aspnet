
namespace G1AspNet.Controllers;


public class ImageController
{
    public async static Task<string?> SaveImage (IWebHostEnvironment environment, IFormFile? imageFile)
    {
        if (imageFile != null && imageFile.Length > 0)
        {
            // saca la ubicación de las imagenes
            string carpeta = Path.Combine(
                environment.WebRootPath,
                "images/clothingItems"
            );

            // crea las carpetas si no existen
            Directory.CreateDirectory(carpeta);

            // genera un nombre único para el archivo
            string extension = Path.GetExtension(imageFile.FileName);
            string nombreArchivo = $"{Guid.NewGuid()}{extension}";

            string rutaCompleta = Path.Combine(
                carpeta,
                nombreArchivo
            );

            // Guarda el archivo fisicamente
            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // devuelve la ruta en la base de datos
            return $"/images/clothingItems/{nombreArchivo}";
        }

        return null;
    }


    public static void DeleteImage(IWebHostEnvironment environment, string? imageFileName)
    {
        if (string.IsNullOrEmpty(imageFileName))
            return;

        // Obtener la ruta física de wwwroot
        string webRoot = environment.WebRootPath;

        // Convertir la ruta relativa en ruta física
        string relativePath = imageFileName.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        string fullPath = Path.Combine(webRoot, relativePath);

        // Comprobar que el archivo existe
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}