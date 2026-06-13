using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetGuardAPI.Data;
using NetGuardAPI.Models;

namespace NetGuardAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TecnicosController : ControllerBase
{
    private readonly AppDbContext _context;

    public TecnicosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTecnicos()
    {
        return Ok(await _context.Tecnicos.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> CrearTecnico(Tecnico tecnico)
    {
        _context.Tecnicos.Add(tecnico);
        await _context.SaveChangesAsync();

        return Ok(tecnico);
    }
}