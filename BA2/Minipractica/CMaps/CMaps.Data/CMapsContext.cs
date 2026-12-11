using Microsoft.EntityFrameworkCore;
using Minipractica.CMaps.Data.Serveis;
using Minipractica.Entitats;

namespace Minipractica.CMaps.Data.Entitats;



public class CMapsContext : DbContext
{
    
    
    public static string RutaSqlite => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "CMaps.db");

    
    public DbSet<LlocPublic> Llocs { get; set; }
    public DbSet<Usuari> Usuaris { get; set; }
    public DbSet<Ressenya> Ressenyes { get; set; }
    public DbSet<Zona> Zones { get; set; }
    
    protected override void ConfigureConventions(
        ModelConfigurationBuilder b)
        => b.Properties<DateTime>().HaveConversion<UtcConverter>();


    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder
                .UseSqlite($"Data Source={RutaSqlite}")
                .UseLazyLoadingProxies(); 
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        //FLUENT API


        modelBuilder.Entity<Zona>()
            .HasOne(z => z.ZonaPare)
            .WithMany(z => z.Subzones)
            .HasForeignKey(z => z.IdZonaPare)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Usuari>() //Entity es tabla
            .HasIndex(u => u.NomUsuari) //property es columna
            // En algunos casos se pone .HasIndex y en otros se pone .Property
            .IsUnique();

        modelBuilder.Entity<Usuari>()
            .HasIndex(u => u.Email)
            .IsUnique();


        modelBuilder.Entity<Ressenya>()
            .HasIndex(r => new { r.UsuariId , r.LlocId}) 
            // El "new {*}" crea un objeto anónimo para agrupar varias propiedades
        .IsUnique();

        modelBuilder.Entity<LlocPublic>()
            .Property(lp => lp.Preu)
            .HasPrecision(4, 2);
        
        // CONVERSIÓN DE ENUM A STRING
        modelBuilder.Entity<Zona>()
            .Property(z => z.Tipus)
            .HasConversion<string>();
        
        modelBuilder.Entity<Zona>()
            .Property(z => z.Tipus)
            .HasConversion<string>();
        
        modelBuilder.Entity<LlocPublic>()
            .Property(l => l.Tipus)
            .HasConversion<string>();
        
        modelBuilder.Entity<LlocPublic>()
            .Property(l => l.Estat)
            .HasConversion<string>();
        modelBuilder.Entity<Ressenya>()
            .HasOne(r => r.Usuari)
            .WithMany(u => u.Ressenyes)
            .HasForeignKey(r => r.UsuariId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<LlocPublic>()
            .HasIndex(l => new { l.Latitud, l.Longitud });


        
        
        Seed.Aplicar(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
    public CMapsContext() { }
    public CMapsContext(DbContextOptions<CMapsContext> options) : base(options) { }
}
