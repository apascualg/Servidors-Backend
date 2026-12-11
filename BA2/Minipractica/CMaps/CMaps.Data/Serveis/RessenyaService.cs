using Minipractica.CMaps.Data.Entitats;
using Minipractica.CMaps.Data.Excepcions;
using Minipractica.Entitats;

namespace Minipractica.CMaps.Data.Serveis;

public class RessenyaService (CMapsContext ctx)
{
    public Ressenya Afegir(int idLloc, int idUsuari, Ressenya r)
    {
        LlocPublic l = ctx.Llocs.Find(idLloc);
        if (l == null)
        {
            throw new NoTrobatException("No se ha encontrado el lugar de cruising");
        }
        Usuari u = ctx.Usuaris.Find(idUsuari);
        if (u == null)
        {
            throw new NoTrobatException("No se ha encontrado el lugar de cruising");
        }

        if (l.Estat == Estat.TANCAT)
        {
            throw new ConflicteException("Haces cruising en sitios cerrados?");
        }

        if (l.IdCreador == idUsuari)
        {
            throw new ProhibitException("Con esta api no te tiras flores");
        }

        if (ctx.Ressenyes.Any(x => x.LlocId == idLloc && x.UsuariId == idUsuari))
        // Básicamente esto comprueba que no existan reseñas del sitio hechas por el mismo usuario.
        // Any básicamente funciona como un where (las condiciones que te de la gana) pero solo devuelve true o false en base a si algo existe con esas condiciones.
        {
            throw new ConflicteException("Ya has hecho una reseña de este sitio");
        }

        if (r.Olor > 5 || r.Olor < 1 || r.Neteja > 5 || r.Neteja < 1 || r.Privacitat > 5 || r.Privacitat < 1)
        {
            throw new DadesInvalidesException("Notas fuera de límites");
        }
        
        r.LlocId = idLloc;
        r.UsuariId = idUsuari;
        r.Data = DateTime.UtcNow;
        r.Usuari = u;
        
        // Estas 4 líneas se deben añadir.
        // Cuando creamos la reseña, estos valen 0.
        // Básicamente si no lo añadimos, al ejecutar el programa dará un error muy feo.
        
        u.Karma += 2; // Añadimos el karma
        ctx.Ressenyes.Add(r); // Añadimos la reseña a la base de datos
        ctx.SaveChanges(); // Guardamos los cambios
        
        return r; // Devolvemos la reseña
    }

    public (List<Ressenya> Elements, int Total) DeLloc(int idLloc, string? ordre, int pagina, int mida)
    {
        LlocPublic l = ctx.Llocs.Find(idLloc);
        if (l == null)
        {
            throw new NoTrobatException("No se ha encontrado el lugar de cruising");
        }
        
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;
        
        

        IQueryable <Ressenya> ressenyes = ctx.Ressenyes.Where(q=>q.LlocId == idLloc);
        int total = ressenyes.Count();
        
        string? ordreLower = ordre?.ToLower();
        if (ordreLower == "millors")
        {
            ressenyes = ressenyes.OrderByDescending(q => q.Neteja + q.Olor + q.Privacitat); // Ordenamos de forma descendiente
        }
        else if (ordreLower == "pitjors")
        {
            ressenyes = ressenyes.OrderBy(q => q.Neteja + q.Olor + q.Privacitat); // Ordenamos de forma ascendiente
        }
        else
        {
            ressenyes = ressenyes.OrderByDescending(q => q.Data); // Ordenamos por fecha
        }
        
        var elements = ressenyes
            .Skip((pagina - 1) * mida)
            
            .Take(mida)
            .ToList();
        return (elements, total);
    }
}