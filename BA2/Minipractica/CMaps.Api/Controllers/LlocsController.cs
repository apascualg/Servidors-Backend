using CMaps.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Minipractica;
using Minipractica.CMaps.Data.Excepcions;
using Minipractica.CMaps.Data.Serveis;
using Minipractica.Entitats;

namespace CMaps.Api.Controllers;

[ApiController]
[Route("api/llocs")]
public class LlocsController(
    LlocService llocs,
    RessenyaService ressenyes,
    UsuariService usuaris) : ControllerBase
{
    [HttpGet]
    public ActionResult<Pagina<LlocResumDTO>> Llistat(
        int? idZona,
        string? cerca,
        TipusLloc? tipus,
        int pagina = 1,
        int mida = 20)
    {
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        var (elements, total) = llocs.Llistat(idZona, cerca, tipus, pagina, mida);
        var dtos = elements.Select(Mapejador.ALlocResum).ToList();

        return Ok(new Pagina<LlocResumDTO>(pagina, mida, total, dtos));
    }

    [HttpGet("{id}")]
    public ActionResult<LlocDetallDTO> Detall(int id)
    {
        try
        {
            var lloc = llocs.Detall(id);
            var mitjanes = llocs.PuntuacioMitjana(id);
            return Ok(Mapejador.ALlocDetall(lloc, mitjanes));
        }
        catch (NoTrobatException e)
        {
            return Problem(e.Message, statusCode: 404);
        }
    }

    [HttpGet("{id}/ressenyes")]
    public ActionResult<Pagina<RessenyaDTO>> Ressenyes(
        int id,
        string? ordre,
        int pagina = 1,
        int mida = 20,
        [FromHeader(Name = "X-Usuari-Id")] int? idUsuari = null)
    {
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;

        try
        {
            var (elements, total) = ressenyes.DeLloc(id, ordre, pagina, mida);
            var dtos = elements.Select(Mapejador.ARessenya).ToList();
            return Ok(new Pagina<RessenyaDTO>(pagina, mida, total, dtos));
        }
        catch (NoTrobatException e)
        {
            return Problem(e.Message, statusCode: 404);
        }
    }

    [HttpPost("{id}/ressenyes")]
    public ActionResult<RessenyaDTO> AfegirRessenya(
        int id,
        RessenyaCreateDTO dto,
        [FromHeader(Name = "X-Usuari-Id")] int? idUsuari)
    {
        if (idUsuari == null || !usuaris.Existeix(idUsuari.Value))
            return Problem("Cal la capçalera X-Usuari-Id amb un usuari existent", statusCode: 401);

        try
        {
            var r = ressenyes.Afegir(id, idUsuari.Value, new Ressenya
            {
                Neteja = dto.Neteja,
                Olor = dto.Olor,
                Privacitat = dto.Privacitat,
                Comentari = dto.Comentari ?? ""
            });
            return StatusCode(201, Mapejador.ARessenya(r));
        }
        catch (NoTrobatException e)       { return Problem(e.Message, statusCode: 404); }
        catch (ProhibitException e)       { return Problem(e.Message, statusCode: 403); }
        catch (ConflicteException e)      { return Problem(e.Message, statusCode: 409); }
        catch (DadesInvalidesException e) { return Problem(e.Message, statusCode: 400); }
    }
}