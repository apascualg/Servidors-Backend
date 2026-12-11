using Microsoft.AspNetCore.Mvc;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/funcionalitats")] // Se declara de una forma más directa que con Laravel
// Directamente ponemos la ruta en el archivo del controlador
public class FuncionalitatsController : ControllerBase
{
    [HttpGet] // Especificamos si es Get, Put, Post o Delete
    public IActionResult Get()
    {
        return Ok(new
        {
            zones = false,
            vots = false,
            denuncies = false,
            geo = false,
            auth = false
        });
    }
}