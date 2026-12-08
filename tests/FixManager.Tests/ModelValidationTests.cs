using System.ComponentModel.DataAnnotations;
using FixManager.Models;

namespace FixManager.Tests;

public class ModelValidationTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, true);
        return results;
    }

    [Fact]
    public void Cliente_ConDatosValidos_DebeSerValido()
    {
        var cliente = new Cliente
        {
            Nombre = "Carlos Martínez",
            Telefono = "809-555-1234",
            Correo = "carlos@gmail.com"
        };

        Assert.Empty(ValidateModel(cliente));
    }

    [Fact]
    public void Cliente_SinNombre_DebeSerInvalido()
    {
        var cliente = new Cliente
        {
            Nombre = "",
            Telefono = "809-555-1234"
        };

        Assert.NotEmpty(ValidateModel(cliente));
    }

    [Fact]
    public void Cliente_ConCorreoInvalido_DebeSerInvalido()
    {
        var cliente = new Cliente
        {
            Nombre = "Carlos Martínez",
            Telefono = "809-555-1234",
            Correo = "correo-invalido"
        };

        Assert.NotEmpty(ValidateModel(cliente));
    }

    [Fact]
    public void Servicio_ConPrecioValido_DebeSerValido()
    {
        var servicio = new Servicio
        {
            Nombre = "Mantenimiento preventivo",
            Precio = 1500
        };

        Assert.Empty(ValidateModel(servicio));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1000001)]
    public void Servicio_ConPrecioFueraDelRango_DebeSerInvalido(decimal precio)
    {
        var servicio = new Servicio
        {
            Nombre = "Mantenimiento preventivo",
            Precio = precio
        };

        Assert.NotEmpty(ValidateModel(servicio));
    }

    [Fact]
    public void Equipo_SinMarca_DebeSerInvalido()
    {
        var equipo = new Equipo
        {
            ClienteId = 1,
            Tipo = "Laptop",
            Marca = ""
        };

        Assert.NotEmpty(ValidateModel(equipo));
    }

    [Fact]
    public void Tecnico_ConDatosValidos_DebeSerValido()
    {
        var tecnico = new Tecnico
        {
            Nombre = "Luis Alberto Gómez",
            Especialidad = "Reparación de hardware",
            Correo = "luis@fixmanager.local"
        };

        Assert.Empty(ValidateModel(tecnico));
    }

    [Fact]
    public void Tecnico_ConCorreoInvalido_DebeSerInvalido()
    {
        var tecnico = new Tecnico
        {
            Nombre = "Luis Alberto Gómez",
            Especialidad = "Reparación de hardware",
            Correo = "correo-invalido"
        };

        Assert.NotEmpty(ValidateModel(tecnico));
    }
}
