using Minipractica.CMaps.Data.Entitats;
using Minipractica.Entitats;

namespace Minipractica.CMaps.Data.Serveis;


public class UsuariService (CMapsContext ctx)
{
    public record UsuariResum(Usuari Usuari, int NumRessenyes, int NumLlocsCreats);
    
    public List<UsuariResum> Llistat()
    {
        return ctx.Usuaris
            .Select(u => new UsuariResum(u, u.Ressenyes.Count, u.LlocsCreats.Count))
            // Select simplemente es como en SQL, una forma distinta de formatar los datos.
            // En este caso, con el record ponemos los datos del usuario, su numero de reseñas y su numero de sitios creados.
            .ToList();
    }
    
    public bool Existeix(int idUsuari)
    {
        return ctx.Usuaris.Any(u => u.UsuariID == idUsuari); // Se comprueba si un usuario existe.
    }
}