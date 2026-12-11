using Microsoft.AspNetCore.Mvc;
using Minipractica.CMaps.Data.Serveis;
using Minipractica.Entitats;
namespace CMaps.Api.Controllers;
[ApiController]
[Route("api/zones")]
public class ZonesController(ZonaService zones) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Zona>> Get()
    {
        return zones.Arrels();
    }
}