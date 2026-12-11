using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Minipractica.Entitats;

public class Zona
{
    [Key]
    [JsonPropertyName("id")]
    public int IdZona { get; set; }
    [StringLength(80)]
    public string Nom { get; set; }
    
    public TipusZona Tipus { get; set; }
    
    public int? IdZonaPare { get; set; }
    
    public virtual Zona? ZonaPare { get; set; }
    [JsonIgnore]
    public virtual List<Zona> Subzones { get; set; } = new();
    [JsonIgnore]
    public virtual List<LlocPublic> Llocs { get; set; } = new();
    
    // Poner signo de interrogación después del tipo de valor indica que puede ser NULL
}
