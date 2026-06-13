using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetGuardAPI.Data;

namespace NetGuardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("incidentes")]
    public async Task<IActionResult> ReporteIncidentes()
    {
        var reporte = new
        {
            TotalIncidentes = await _context.Incidentes.CountAsync(),
            Registrados = await _context.Incidentes.CountAsync(i => i.Estado == "Registrado"),
            Asignados = await _context.Incidentes.CountAsync(i => i.Estado == "Asignado"),
            EnProgreso = await _context.Incidentes.CountAsync(i => i.Estado == "En progreso"),
            Resueltos = await _context.Incidentes.CountAsync(i => i.Estado == "Resuelto"),
            Cerrados = await _context.Incidentes.CountAsync(i => i.Estado == "Cerrado")
        };

        return Ok(reporte);
    }

    [HttpGet("tecnicos")]
    public async Task<IActionResult> ReporteTecnicos()
    {
        var reporte = await _context.Tecnicos
            .Select(t => new
            {
                t.Id,
                t.Nombre,
                t.Especialidad,
                IncidentesAsignados =
                    _context.Incidentes.Count(i => i.TecnicoId == t.Id)
            })
            .ToListAsync();

        return Ok(reporte);
    }
}