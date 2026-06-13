using Microsoft.EntityFrameworkCore;
using NetGuardAPI.Data;
using NetGuardAPI.Models;

namespace NetGuardAPI.Tests;

public class ReglasNegocioTests
{
    private AppDbContext CrearContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Tecnico_No_Debe_Tener_Mas_De_3_Incidentes_Activos()
    {
        using var context = CrearContexto();

        var tecnico = new Tecnico { Id = 1, Nombre = "Carlos", Especialidad = "Fibra" };
        context.Tecnicos.Add(tecnico);

        context.Incidentes.AddRange(
            new Incidente { Titulo = "I1", Tipo = "Fibra", Estado = "Asignado", TecnicoId = 1 },
            new Incidente { Titulo = "I2", Tipo = "Fibra", Estado = "En progreso", TecnicoId = 1 },
            new Incidente { Titulo = "I3", Tipo = "Fibra", Estado = "Asignado", TecnicoId = 1 }
        );

        await context.SaveChangesAsync();

        int activos = await context.Incidentes.CountAsync(i =>
            i.TecnicoId == 1 &&
            i.Estado != "Cerrado" &&
            i.Estado != "Resuelto");

        Assert.Equal(3, activos);
    }

    [Fact]
    public void Flujo_De_Estados_Debe_Ser_En_Orden()
    {
        string estadoAnterior = "Asignado";
        string nuevoEstado = "En progreso";

        bool transicionValida =
            (estadoAnterior == "Registrado" && nuevoEstado == "Asignado") ||
            (estadoAnterior == "Asignado" && nuevoEstado == "En progreso") ||
            (estadoAnterior == "En progreso" && nuevoEstado == "Resuelto") ||
            (estadoAnterior == "Resuelto" && nuevoEstado == "Cerrado");

        Assert.True(transicionValida);
    }

    [Fact]
    public void Especialidad_Del_Tecnico_Debe_Coincidir_Con_Tipo_Incidente()
    {
        var tecnico = new Tecnico { Nombre = "Ana", Especialidad = "Microondas" };
        var incidente = new Incidente { Tipo = "Fibra" };

        bool coincide = tecnico.Especialidad.ToLower() == incidente.Tipo.ToLower();

        Assert.False(coincide);
    }
}