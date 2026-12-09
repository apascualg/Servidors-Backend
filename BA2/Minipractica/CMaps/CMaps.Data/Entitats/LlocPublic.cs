using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Minipractica.Entitats;

public class LlocPublic
{
    [Key]
    public int LlocID { get; set; }
    
    [StringLength(80, MinimumLength = 3)]
    public string Nom { get; set; }
    
    [StringLength(200)]
    public string Adreca { get; set;  }
    
    public TipusLloc Tipus { get; set; }
    
    public bool EsGratuit { get; set; }
    
    public decimal Preu { get; set; }
    
    public bool Accessible { get; set; }
    
    public bool TeCanviador { get; set; }
    
    public bool Unisex { get; set; }
    
    [StringLength(50)]
    public string Horari { get; set; }

    [DefaultValue(Estat.ACTIU)] public Estat Estat { get; set; } = Estat.ACTIU;
    
    public DateTime DataAlta { get; set; }
    
    public int ZonaId { get; set; }
    
    [ForeignKey(nameof(Creador))]
    public int IdCreador { get; set; }
    
    [ForeignKey(nameof(IdCreador))]
    
    // Virtual sirve para el Lazy Loading
    public virtual Usuari Creador { get; set; }
    
    public double Latitud { get; set; } 
    
    public double Longitud { get; set; }
    
    public virtual Zona Zona { get; set; }
    
    public virtual List<Ressenya> Ressenyes { get; set; } = new();
}