namespace NetGuardAPI.Models;

public class HistorialEstado
{
    public int Id { get; set; }
    public int IncidenteId { get; set; }
    public Incidente? Incidente { get; set; }

    public string EstadoAnterior { get; set; } = string.Empty;
    public string EstadoNuevo { get; set; } = string.Empty;
    public string Comentario { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; } = DateTime.Now;
}