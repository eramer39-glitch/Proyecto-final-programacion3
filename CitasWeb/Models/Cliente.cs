using System.ComponentModel.DataAnnotations;

namespace CitasWeb.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [Display(Name = "Teléfono")]
    [Phone(ErrorMessage = "Ingresa un teléfono válido.")]
    [StringLength(30)]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
    [StringLength(254)]
    public string? Correo { get; set; }
}
