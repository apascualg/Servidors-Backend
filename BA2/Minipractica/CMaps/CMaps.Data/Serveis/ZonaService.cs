using Minipractica.CMaps.Data.Entitats;
using Minipractica.Entitats;

namespace Minipractica.CMaps.Data.Serveis;

public class ZonaService (CMapsContext ctx)
{
    public List<Zona> Arrels()
    {
        return ctx.Zones
            .Where(z => z.IdZonaPare == null)// Básicamente esto devuelve las zonas que no tienen padre.
            // En base a los seeders la unica que no tiene es España.
            .ToList();
    }
}