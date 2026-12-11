using Minipractica.CMaps.Data.Entitats;
using Minipractica.CMaps.Data.Excepcions;
using Minipractica.CMaps.Data.Serveis;
using Minipractica.Entitats;

using var ctx = new CMapsContext();
ctx.Database.EnsureDeleted();   // cada execució parteix del seed
ctx.Database.EnsureCreated();   // taules + seed
 
var zones = new ZonaService(ctx);
var llocs = new LlocService(ctx);
var ressenyes = new RessenyaService(ctx);
var usuaris = new UsuariService(ctx);


void Prova(string que, Action accio)
{
    try { accio(); Console.WriteLine($"{que}: no ha fallat!"); }
    catch (CMapsException e)
    { Console.WriteLine($"{que}: {e.GetType().Name} - {e.Message}"); }
}
 
Prova("Duplicada", () => ressenyes.Afegir(10, 3, new Ressenya
    { Neteja = 4, Olor = 4, Privacitat = 4 }));

// =========================================================
// 1. Arbre de zones complet amb sagnat (funció recursiva)
// =========================================================


Console.WriteLine("=== 1. ARBRE DE ZONES ===");
void MostrarZona(Zona z, int nivell)
{
    Console.WriteLine($"{new string(' ', nivell * 2)}- {z.Nom} ({z.Tipus})");
    foreach (var sub in z.Subzones) // lazy loading
    {
        MostrarZona(sub, nivell + 1);
        // Esto funciona de la siguiente forma
        
        // España -> Cataluña -> Valles Occidental -> Sabadell -> Can Rull ... / TERMINA BARRIOS DE SABADELL Y VALLES ORIENTAL
        // VUELVE A CATALUÑA
        // VE VALLES ORIENTAL
        // Cataluña -> Valles Oriental -> Granollers -> ...
        
        
        // Basicamente estamos dentro de una funcion MostrarZona (ESPAÑA) -> Que está dentro de una función MostrarZona (CATALUÑA) y asi.
        // Si por ejemplo Can Rull tuviera muchas calles, no pasaría a Can Llong hasta que MostrarZona no escribiera todas las calles quedando así
        // - Can Rull
        //      - Lluis Companys
        //      - etc
        // - Can Llong
        //      - Ronda Europa
    }
}
foreach (var arrel in zones.Arrels())
{
    MostrarZona(arrel, 0);
}

Console.WriteLine("\n=== 2. LLISTAT DE LLOCS (cerca: 'lavabo') ===");
var (elements, total) = llocs.Llistat(idZona: null, cerca: "lavabo", tipus: null, pagina: 1, mida: 20);
// El nombre de la variable está entre parentesis ya que realmente es una tupla
// Se están declarando dos variables en una sola linea, en una tenemos todos los sitios encontrados y en otra la cantidad.

Console.WriteLine($"Total trobats: {total}");
foreach (var l in elements)
{
    Console.WriteLine($"- [{l.LlocID}] {l.Nom} | Ressenyes: {l.Ressenyes.Count}"); // Aquí simplemente desplegamos la información
}

// =========================================================
// 3. Detall i mitjanes: un lloc amb ressenyes (2) i un sense (8)
// =========================================================
Console.WriteLine("\n=== 3. DETALL I MITJANES ===");
void MostrarDetall(int idLloc)
{
    var lloc = llocs.Detall(idLloc);
    var m = llocs.PuntuacioMitjana(idLloc);
    Console.WriteLine($"Lloc: {lloc.Nom} ({lloc.Zona.Nom}) - Creador: {lloc.Creador.NomUsuari}");
    
    
    Console.WriteLine($"Mitjanes -> Neteja: {m.Neteja?.ToString("0.00") ?? "null"}, " +
                      $"Olor: {m.Olor?.ToString("0.00") ?? "null"}, " +
                      $"Privacitat: {m.Privacitat?.ToString("0.00") ?? "null"}, " +
                      $"Global: {m.Global?.ToString("0.00") ?? "null"}");
}
MostrarDetall(2); // Lavabos Parc de Catalunya (4 ressenyes)
MostrarDetall(8); // Benzinera Carretera de Martorell (0 ressenyes -> tot null)


// =========================================================
// 4. Ressenya nova correcta + karma abans i després (+2)
// =========================================================
Console.WriteLine("\n=== 4. NOVA RESSENYA CORRECTA ===");
var autor = ctx.Usuaris.Find(1)!; // Fulanito
Console.WriteLine($"Karma abans ({autor.NomUsuari}): {autor.Karma}");
var nova = ressenyes.Afegir(8, 1, new Ressenya
{
    Neteja = 4,
    Olor = 3,
    Privacitat = 5,
    Comentari = "Molt correcte per ser una benzinera"
});
Console.WriteLine($"Ressenya afegida #{nova.IdRessenya} per {nova.Usuari.NomUsuari} el {nova.Data}");
Console.WriteLine($"Karma després ({autor.NomUsuari}): {autor.Karma}");


// =========================================================
// 5. Tots els errors de RessenyaService.Afegir
// =========================================================
Console.WriteLine("\n=== 5. ERRORS D'AFEGIR ===");
void Prova5(string que, Action accio)
{
    try
    {
        accio();
        Console.WriteLine($"{que}: no ha fallat!");
    }
    catch (CMapsException e)
    {
        Console.WriteLine($"{que}: {e.GetType().Name} - {e.Message}");
    }
}
// Lloc 1 (Boyberry, creador 1, usuari 2 ja l'ha ressenyat)

Prova5("Duplicada", () => ressenyes.Afegir(1, 2, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4, Comentari = "Repe" }));
Prova5("Lloc propi", () => ressenyes.Afegir(1, 1, new Ressenya { Neteja = 5, Olor = 5, Privacitat = 5, Comentari = "El meu" }));
Prova5("Criteri fora de rang", () => ressenyes.Afegir(1, 4, new Ressenya { Neteja = 7, Olor = 4, Privacitat = 4, Comentari = "Mal" }));
Prova5("Lloc inexistent", () => ressenyes.Afegir(999, 1, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4, Comentari = "No existeix" }));
Prova5("Lloc tancat", () => ressenyes.Afegir(10, 1, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4, Comentari = "Tancat" }));

// =========================================================
// 6. Ressenyes ordenades per 'millors' + llistat d'usuaris
// =========================================================
Console.WriteLine("\n=== 6. RESSENYES DEL LLOC 2 ORDENADES PER MILLORS ===");
var (ressenyesLloc, totalRessenyes) = ressenyes.DeLloc(2, "millors", 1, 20);
Console.WriteLine($"Total ressenyes: {totalRessenyes}");
foreach (var r in ressenyesLloc) // Hacemos un foreach con todas las reseñas del sitio 2
{
    int suma = r.Neteja + r.Olor + r.Privacitat;
    Console.WriteLine($"- {r.Usuari.NomUsuari}: N={r.Neteja}, O={r.Olor}, P={r.Privacitat} (suma={suma}) -> \"{r.Comentari}\"");
}
Console.WriteLine("\n=== 7. LLISTAT D'USUARIS AMB COMPTATGES ===");
foreach (var u in usuaris.Llistat()) // Hacemos un foreach de los usuarios con una de las funciones de los ejercicios
{
    Console.WriteLine($"- {u.Usuari.NomUsuari} | Karma: {u.Usuari.Karma} | Ressenyes: {u.NumRessenyes} | Llocs creats: {u.NumLlocsCreats}");
}


