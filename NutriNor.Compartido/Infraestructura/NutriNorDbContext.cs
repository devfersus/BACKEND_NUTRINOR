using Microsoft.EntityFrameworkCore;
using NutriNor.Compartido.Comun;

namespace NutriNor.Compartido.Infraestructura;

/// <summary>
/// DbContext único para toda la base de datos NutriNor (PostgreSQL 16).
/// El esquema ya existe: NO generar migraciones que modifiquen tablas existentes.
/// Los módulos registran sus entidades mediante IEntityTypeConfiguration separadas.
/// </summary>
public class NutriNorDbContext : DbContext
{
    public NutriNorDbContext(DbContextOptions<NutriNorDbContext> options) : base(options)
    {
        // Todo guardado va en una transacción: ahí se informa el usuario para la auditoría
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Always;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica las configuraciones Fluent de todos los ensamblados NutriNor cargados.
        // Cada módulo (Contactos, Inventario, …) registra sus IEntityTypeConfiguration
        // en su propio ensamblado; al estar todos referenciados por la API, estarán
        // disponibles en AppDomain en tiempo de ejecución.
        var nutriAssemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.GetName().Name?.StartsWith("NutriNor") == true);

        foreach (var asm in nutriAssemblies)
            modelBuilder.ApplyConfigurationsFromAssembly(asm);

        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // La cadena de conexión la inyecta Program.cs; aquí solo aplicamos la convención.
        if (!optionsBuilder.IsConfigured) return;
        base.OnConfiguring(optionsBuilder);
    }
}
