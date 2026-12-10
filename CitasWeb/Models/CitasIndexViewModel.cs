namespace CitasWeb.Models;

public class CitasIndexViewModel
{
    public int ClienteId { get; set; }
    public int ServicioId { get; set; }
    public DateTime FechaHora { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public IReadOnlyList<Cliente> Clientes { get; set; } = [];
    public IReadOnlyList<Servicio> Servicios { get; set; } = [];
    public IReadOnlyList<Cita> Citas { get; set; } = [];
    public decimal Ingresos { get; set; }
}
