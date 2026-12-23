using Microsoft.AspNetCore.Mvc;
using Vidrieria.Models;

namespace Vidrieria.Controllers;

public class ClientesController : Controller
{
    public IActionResult Index()
    {
        var clientes = new List<Cliente>
        {
            new Cliente { Id = 1, Nombre = "Ana", Apellido = "Pérez", Direccion = "Belgrano 123", Telefono = "2664111111" },
            new Cliente { Id =2, Nombre = "Mateo", Apellido = "Sosa", Direccion = "Juan Llerena 1230",HorarioDisponible = "De 9 a 13 hs", Telefono = "2657244771"}
        };

        return View(clientes);
    }
}
