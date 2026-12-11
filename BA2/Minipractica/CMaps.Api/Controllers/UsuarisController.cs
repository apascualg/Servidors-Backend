using CMaps.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Minipractica.CMaps.api.Controllers;
using Minipractica.CMaps.Data.Serveis;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/usuaris")]
public class UsuarisController(UsuariService usuaris) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<UsuariDTO>> Get()
    {
        var llista = usuaris.Llistat()
            .Select(Mapejador.AUsuari)
            .ToList();
        return Ok(llista);
    }
}