using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using G1AspNet.Enums;

namespace G1AspNet.Models;

public class ClothingItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres.")]
    public string? Description { get; set; }
    
    [Required(ErrorMessage = "El color es obligatorio.")]
    public ClothingColor? Color { get; set; }
    
    [Required(ErrorMessage = "El material es obligatorio.")]
    public ClothingMaterial? Material { get; set; }
    
    [Required(ErrorMessage = "El tipo de talla es obligatorio.")]
    public SizeType? SizeType { get; set; }

    [Required(ErrorMessage = "La talla es obligatoria")]
    [StringLength(10)]
    public string Size { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    public ItemCondition? Condition { get; set; }

    [Required(ErrorMessage = "La disponibilidad es obligatoria.")]
    public ItemStatus? Status { get; set; }

    [StringLength(260, ErrorMessage = "El nombre del fichero no puede superar los 260 caracteres.")]
    public string? ImageFileName { get; set; } // guarda la direccion de la imagen

    // N ClothingItem → 1 Category (obligatoria)
    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [Display(Name = "Categoría")]
    public int? CategoryId { get; set; }
    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }

    // N ClothingItem → 1 Location (obligatoria: dónde está guardada la prenda)
    [Required(ErrorMessage = "La sede es obligatoria.")]
    [Display(Name = "Sede")]
    public int? LocationId { get; set; }
    
    [ForeignKey("LocationId")]
    public Location? Location { get; set; }

    // N ClothingItem → 0..1 Donation (opcional, por eso int?: la prenda puede no venir de una donación)
    [Display(Name = "Donación")]
    public int? DonationId { get; set; }
    
    [ForeignKey("DonationId")]
    public Donation? Donation { get; set; }

    // 1 ClothingItem → N Reservation
    public List<Reservation> Reservations { get; set; } = new();

    // para recibir el archivo de imagen enviado desde el formulario
    [NotMapped]
    public IFormFile? ImageFile { get; set; }
}
