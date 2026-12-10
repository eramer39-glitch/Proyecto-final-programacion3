using System.ComponentModel.DataAnnotations;

namespace CitasWeb.Models;

public class Cita
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un cliente.")]
    public int ClienteId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un servicio.")]
    public int ServicioId { get; set; }

    public DateTime FechaHora { get; set; }

    [Required]
    [StringLength(20)]
    public string Estado { get; set; } = "Pendiente";

    public Cliente? Cliente { get; set; }
    public Servicio? Servicio { get; set; }
}
