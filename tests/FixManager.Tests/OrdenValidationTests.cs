using System.ComponentModel.DataAnnotations;
using FixManager.Models;

namespace FixManager.Tests;

public class OrdenValidationTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, true);
        return results;
    }

    [Fact]
    public void Orden_ConProblemaValido_DebeSerValida()
    {
        var orden = new OrdenServicio
        {
            EquipoId = 1,
            ServicioId = 1,
            Problema = "El equipo presenta lentitud."
        };

        Assert.Empty(ValidateModel(orden));
    }

    [Fact]
    public void Orden_SinProblema_DebeSerInvalida()
    {
        var orden = new OrdenServicio
        {
            EquipoId = 1,
            ServicioId = 1,
            Problema = ""
        };

        Assert.NotEmpty(ValidateModel(orden));
    }

    [Fact]
    public void Orden_ConProblemaMayorA1000Caracteres_DebeSerInvalida()
    {
        var orden = new OrdenServicio
        {
            EquipoId = 1,
            ServicioId = 1,
            Problema = new string('A', 1001)
        };

        Assert.NotEmpty(ValidateModel(orden));
    }

    [Fact]
    public void Orden_Nueva_DebeIniciarEnEstadoPendiente()
    {
        var orden = new OrdenServicio();

        Assert.Equal(EstadoOrden.Pendiente, orden.Estado);
    }

    [Fact]
    public void Orden_Nueva_DebeTenerFechaRecepcion()
    {
        var orden = new OrdenServicio();

        Assert.NotEqual(default, orden.FechaRecepcion);
    }

    [Fact]
    public void Historial_ConUsuarioValido_DebeSerValido()
    {
        var historial = new HistorialOrden
        {
            Usuario = "Administrador"
        };

        Assert.Empty(ValidateModel(historial));
    }

    [Fact]
    public void Historial_SinUsuario_DebeSerInvalido()
    {
        var historial = new HistorialOrden
        {
            Usuario = ""
        };

        Assert.NotEmpty(ValidateModel(historial));
    }

    [Fact]
    public void Historial_ConUsuarioMayorA150Caracteres_DebeSerInvalido()
    {
        var historial = new HistorialOrden
        {
            Usuario = new string('A', 151)
        };

        Assert.NotEmpty(ValidateModel(historial));
    }

    [Fact]
    public void Historial_ConObservacionMayorA1000Caracteres_DebeSerInvalido()
    {
        var historial = new HistorialOrden
        {
            Usuario = "Administrador",
            Observacion = new string('A', 1001)
        };

        Assert.NotEmpty(ValidateModel(historial));
    }

    [Fact]
    public void Historial_Nuevo_DebeTenerFechaAutomatica()
    {
        var historial = new HistorialOrden();

        Assert.NotEqual(default, historial.Fecha);
    }
}
