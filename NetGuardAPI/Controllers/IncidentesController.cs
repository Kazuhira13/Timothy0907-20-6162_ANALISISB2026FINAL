using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetGuardAPI.Data;
using NetGuardAPI.Models;

namespace NetGuardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentesController : ControllerBase
{
    private readonly AppDbContext _context;

    public IncidentesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetIncidentes()
    {
        var incidentes = await _context.Incidentes
            .Include(i => i.Tecnico)
            .ToListAsync();

        return Ok(incidentes);
    }

    [HttpPost]
    public async Task<IActionResult> CrearIncidente(Incidente incidente)
    {
        incidente.Estado = "Registrado";
        incidente.FechaRegistro = DateTime.Now;

        _context.Incidentes.Add(incidente);
        await _context.SaveChangesAsync();

        return Ok(incidente);
    }
    [HttpPut("{id}/asignar/{tecnicoId}")]
public async Task<IActionResult> AsignarTecnico(int id, int tecnicoId)
{
    var incidente = await _context.Incidentes.FindAsync(id);
    if (incidente == null)
        return NotFound("Incidente no encontrado.");

    var tecnico = await _context.Tecnicos.FindAsync(tecnicoId);
    if (tecnico == null)
        return NotFound("Técnico no encontrado.");

    if (tecnico.Especialidad.ToLower() != incidente.Tipo.ToLower())
        return BadRequest("El técnico no tiene la especialidad requerida para este incidente.");

    int activos = await _context.Incidentes.CountAsync(i =>
        i.TecnicoId == tecnicoId &&
        i.Estado != "Cerrado" &&
        i.Estado != "Resuelto");

    if (activos >= 3)
        return BadRequest("El técnico ya tiene 3 incidentes activos.");

    var estadoAnterior = incidente.Estado;

    incidente.TecnicoId = tecnicoId;
    incidente.Estado = "Asignado";

    _context.HistorialEstados.Add(new HistorialEstado
    {
        IncidenteId = incidente.Id,
        EstadoAnterior = estadoAnterior,
        EstadoNuevo = "Asignado",
        Comentario = $"Incidente asignado al técnico {tecnico.Nombre}"
    });

    await _context.SaveChangesAsync();

    return Ok(incidente);
}
[HttpPut("{id}/estado/{nuevoEstado}")]
public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
{
    var incidente = await _context.Incidentes.FindAsync(id);

    if (incidente == null)
        return NotFound("Incidente no encontrado.");

    var estadosValidos = new List<string>
    {
        "Registrado",
        "Asignado",
        "En progreso",
        "Resuelto",
        "Cerrado"
    };

    if (!estadosValidos.Contains(nuevoEstado))
        return BadRequest("Estado no válido.");

    string estadoAnterior = incidente.Estado;

    bool transicionValida =
        (estadoAnterior == "Registrado" && nuevoEstado == "Asignado") ||
        (estadoAnterior == "Asignado" && nuevoEstado == "En progreso") ||
        (estadoAnterior == "En progreso" && nuevoEstado == "Resuelto") ||
        (estadoAnterior == "Resuelto" && nuevoEstado == "Cerrado");

    if (!transicionValida)
        return BadRequest("No se permite esa transición de estado.");

    incidente.Estado = nuevoEstado;

    if (nuevoEstado == "Cerrado")
        incidente.FechaCierre = DateTime.Now;

    _context.HistorialEstados.Add(new HistorialEstado
    {
        IncidenteId = incidente.Id,
        EstadoAnterior = estadoAnterior,
        EstadoNuevo = nuevoEstado,
        Comentario = $"Cambio de estado a {nuevoEstado}"
    });

    await _context.SaveChangesAsync();

    return Ok(incidente);
}
[HttpPut("{id}/reasignar/{nuevoTecnicoId}")]
public async Task<IActionResult> ReasignarTecnico(int id, int nuevoTecnicoId)
{
    var incidente = await _context.Incidentes.FindAsync(id);

    if (incidente == null)
        return NotFound("Incidente no encontrado.");

    var tecnico = await _context.Tecnicos.FindAsync(nuevoTecnicoId);

    if (tecnico == null)
        return NotFound("Técnico no encontrado.");

    incidente.TecnicoId = nuevoTecnicoId;

    _context.HistorialEstados.Add(new HistorialEstado
    {
        IncidenteId = incidente.Id,
        EstadoAnterior = incidente.Estado,
        EstadoNuevo = incidente.Estado,
        Comentario = $"Incidente reasignado al técnico {tecnico.Nombre}"
    });

    await _context.SaveChangesAsync();

    return Ok(incidente);
}
[HttpPut("escalar")]
public async Task<IActionResult> EscalarIncidentes()
{
    var limite = DateTime.Now.AddHours(-2);

    var incidentes = await _context.Incidentes
        .Where(i =>
            i.Estado == "Registrado" &&
            (i.Severidad == "Crítico" || i.Severidad == "Urgente") &&
            i.FechaRegistro <= limite &&
            i.Escalado == false)
        .ToListAsync();

    foreach (var incidente in incidentes)
    {
        incidente.Escalado = true;

        _context.HistorialEstados.Add(new HistorialEstado
        {
            IncidenteId = incidente.Id,
            EstadoAnterior = incidente.Estado,
            EstadoNuevo = incidente.Estado,
            Comentario = "Incidente escalado automáticamente por superar 2 horas sin atención."
        });
    }

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Mensaje = "Escalado automático ejecutado.",
        TotalEscalados = incidentes.Count
    });
}
}