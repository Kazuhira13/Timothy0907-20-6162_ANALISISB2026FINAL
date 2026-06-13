using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetGuardAPI.Data;

namespace NetGuardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HistorialController : ControllerBase
{
    private readonly AppDbContext _context;

    public HistorialController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{incidenteId}")]
    public async Task<IActionResult> ObtenerHistorial(int incidenteId)
    {
        var historial = await _context.HistorialEstados
            .Where(h => h.IncidenteId == incidenteId)
            .OrderBy(h => h.FechaCambio)
            .ToListAsync();

        return Ok(historial);
    }
}