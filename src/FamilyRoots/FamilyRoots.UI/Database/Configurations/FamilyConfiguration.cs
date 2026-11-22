using FamilyRoots.UI.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FamilyRoots.UI.Database.Configurations;

/// <summary>Configures families and their members.</summary>
public sealed class FamilyConfiguration : IEntityTypeConfiguration<Family>
{
    /// <summary>Configures the family table, its relationships, and initial data.</summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<Family> builder)
    {
        builder.ToTable("Families");
        builder.HasKey(family => family.Id);
        builder.Property(family => family.Name).IsRequired();

        builder.HasMany(family => family.People)
            .WithMany(person => person.Families)
            .UsingEntity<FamilyMember>();

        builder.HasData(
            new Family { Id = 1, Name = "Maraszkiewicz" },
            new Family { Id = 2, Name = "Rosiak" },
            new Family { Id = 3, Name = "Humbla" });
    }
}
