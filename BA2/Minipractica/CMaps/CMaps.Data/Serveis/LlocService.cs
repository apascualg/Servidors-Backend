using Microsoft.EntityFrameworkCore;
using Minipractica.CMaps.Data.Entitats;
using Minipractica.CMaps.Data.Excepcions;
using Minipractica.Entitats;

namespace Minipractica.CMaps.Data.Serveis;

public class LlocService(CMapsContext ctx)

{
    public (List<LlocPublic> Elements, int Total)  Llistat( int? idZona, string? cerca, TipusLloc? tipus, int pagina, int mida) 
        // Devuelvo resultados como una tupla con (List<LlocPublic> Elements, int Total) 
    
    {
        if (pagina < 1) pagina = 1;
        if (mida < 1) mida = 20;
        if (mida > 50) mida = 50;
        
        // Aquí simplemente reajustamos parámetros
        
        // IQueryable sirve para guardar la consulta. Si hiciera un ctx.Llocs.toList traería todo a memoria.
        IQueryable<LlocPublic> query = ctx.Llocs;
        
        // Hacemos las querys opcionales. (Los valores que salen como opcionales en los parámetros de la función.
        if (idZona.HasValue)
            query = query.Where(l => l.ZonaId == idZona.Value); // Buscamos los sitios públicos donde el ID de la zona coincida.
        if (!string.IsNullOrWhiteSpace(cerca))
            query = query.Where(l => EF.Functions.Like(l.Nom, $"%{cerca}%")); // Buscamos los sitios públicos donde el nombre coincida.
        if (tipus.HasValue)
            query = query.Where(l => l.Tipus == tipus.Value); // Buscamos los sitios donde el tipo de sitio coincida.
        
        int total = query.Count(); // Esta query sirve para contar. Básicamente es un .length pero para las bases de datos, supongo.
        
        
        var elements = query
            .OrderBy(l => l.Nom) // Ordenamos los resultados por nombre.
            
            // Las variables mida y pagina basicamente son 
            // Mida => Cuantos resultados quiero por pagina
            // Pagina => Qué página quiero a partir de las que ha creado mida?
            .Skip((pagina - 1) * mida) // Esto básicamente multiplica la página en la que te encuentras por la medida
            
            // Si por ejemplo tienes 5 paginas cada una con 10 elementos
            // Si quieres ver la pagina 4, este calculo hará (4 - 1 (se resta uno porque si no se saltaría las que quieres ver)*10) / Esto devolvería 30.
            // Como quieres ver las 31 a 40 se saltará 30 elementos.
            .Take(mida) // Esto le dice que pillará los próximos 10 elementos (despues de decirle que salte 30)
            .ToList(); // Esto devuelve la lista
        
        // Marc si lees esto estoy con 3 cafes a las 10 de la noche intentando entender algo esto es demasiado para mi cabeza
        
        return (elements, total);
    }

    public LlocPublic Detall(int idLloc)
    {
        // LlocPublic lloc = ctx.Llocs.Where(l => l.LlocID == idLloc); / Inocente de mi he intentado hacer esto

        LlocPublic
            lloc = ctx.Llocs
                .Find(idLloc); // Si quiero encontrar un unico elemento tengo que hacer .Find, .Where devuelve una consulta siempre
        if (lloc == null)
        {
            throw new NoTrobatException("No se ha encontrado el lugar de cruising"); // Lanzamos la excepción como en Java
        }
        return lloc; // Explico pa que sirve esto?
    }
    
    
    public record Mitjanes(double? Neteja, double? Olor, double? Privacitat, double? Global); // Se crea esto ya que lo pide el ejercicio
    // Basicamente un record es una forma de crear  un objeto. Creando un record se crea su constructor y se puede acceder a sus datos como se haría con un objeto normal.



    public Mitjanes PuntuacioMitjana(int idLloc)
    {
        // List<Ressenya> r = ctx.Ressenyes.Where(r => r.LlocId == idLloc).ToList(); De nuevo, esto no sirve ya que se debe calcular por SQL.
        // En el momento en el que hacemos un .ToList, básicamente estamos trayendo a memoria toda la lista.

        IQueryable<Ressenya> ressenyas = ctx.Ressenyes.Where(r => r.LlocId == idLloc); // Esta es una forma de guardar la consulta SQL en una variable
        // Tambien en vez de IQueryable puedo poner simplemente var. CSharp básicamente intenta deducir el tipo de dato en base a lo que hay a la derecha.
        
        // Aquí no hace falta poner un NoTrobatException, ya que se usa a nivel de búsquedas únicas. 
        // Si pusiera un .ToList de algo que no me devuelve nada, me devolvería una lista vacía y no un null.
        
        double? neteja = ressenyas.Average(r => (double?)r.Neteja); // Con esto calculo el promedio.
        // El (double?) es como en Java cuando ponias antes de un valor un tipo de variable en paréntesis. El (?) es para que pueda devolver nulls.
        double? olor = ressenyas.Average(r => (double?)r.Olor);
        double? privacitat = ressenyas.Average(r => (double?)r.Privacitat);
        double? global = (neteja + olor + privacitat) / 3;
        
        return new Mitjanes(neteja, olor, privacitat, global);
    }
    
}