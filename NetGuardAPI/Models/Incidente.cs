namespace NetGuardAPI.Models;

public class Incidente
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
    public string Estado { get; set; } = "Registrado";
    public bool Escalado { get; set; } = false;
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
    public DateTime? FechaCierre { get; set; }

    public int? TecnicoId { get; set; }
    public Tecnico? Tecnico { get; set; }
}