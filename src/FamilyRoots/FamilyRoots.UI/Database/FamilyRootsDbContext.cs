using FamilyRoots.UI.Database.Configurations;
using FamilyRoots.UI.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace FamilyRoots.UI.Database;

/// <summary>Provides access to the family history database.</summary>
public sealed class FamilyRootsDbContext : DbContext
{
    /// <summary>Initializes a new instance of the <see cref="FamilyRootsDbContext"/> class.</summary>
    /// <param name="options">The database context options.</param>
    public FamilyRootsDbContext(DbContextOptions<FamilyRootsDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets the families in the database.</summary>
    public DbSet<Family> Families => Set<Family>();

    /// <summary>Gets the people in the database.</summary>
    public DbSet<Person> People => Set<Person>();

    /// <summary>Gets the relationships between people.</summary>
    public DbSet<PersonRelationship> PersonRelationships => Set<PersonRelationship>();

    /// <summary>Gets the introductory texts about families.</summary>
    public DbSet<FamilyHeader> FamilyHeaders => Set<FamilyHeader>();

    /// <summary>Configures the database model.</summary>
    /// <param name="modelBuilder">The builder used to configure the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new FamilyConfiguration());
        modelBuilder.ApplyConfiguration(new FamilyMemberConfiguration());
        modelBuilder.ApplyConfiguration(new PersonConfiguration());
        modelBuilder.ApplyConfiguration(new PersonRelationshipConfiguration());
        modelBuilder.ApplyConfiguration(new FamilyHeaderConfiguration());
    }
}
