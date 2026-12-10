using System.ComponentModel.DataAnnotations;

namespace CitasWeb.Models;

public class Servicio
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El precio debe ser mayor que cero.")]
    public decimal Precio { get; set; }

    [Range(1, 1440, ErrorMessage = "La duración debe ser mayor que cero.")]
    public int DuracionMinutos { get; set; }
}
