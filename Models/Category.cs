using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G1AspNet.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres.")]
    public string? Description { get; set; }

    // Relación con ClothingItem
    public List<ClothingItem> ClothingItems { get; set; } = new();


    [StringLength(260, ErrorMessage = "El nombre del fichero no puede superar los 260 caracteres.")]
    public string? ImageFileName { get; set; } // guarda la direccion de la imagen

    // para recibir el archivo de imagen enviado desde el formulario
    [NotMapped]
    public IFormFile? ImageFile { get; set; }
}