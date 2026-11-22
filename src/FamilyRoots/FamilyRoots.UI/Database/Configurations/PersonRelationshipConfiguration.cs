using FamilyRoots.UI.Database.Entities;
using FamilyRoots.UI.Database.Configurations.FamilyData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FamilyRoots.UI.Database.Configurations;

/// <summary>Configures relationships between people.</summary>
public sealed class PersonRelationshipConfiguration : IEntityTypeConfiguration<PersonRelationship>
{
    /// <summary>Configures the relationship table, key, and person references.</summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<PersonRelationship> builder)
    {
        builder.ToTable("PersonRelationships");
        builder.HasKey(relationship => relationship.Id);

        builder.HasOne(relationship => relationship.SourcePerson)
            .WithMany(person => person.RelationshipsFrom)
            .HasForeignKey(relationship => relationship.SourcePersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(relationship => relationship.TargetPerson)
            .WithMany(person => person.RelationshipsTo)
            .HasForeignKey(relationship => relationship.TargetPersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(Maraszkiewicz.Relationships);
        builder.HasData(Rosiak.Relationships);
        builder.HasData(Humbla.Relationships);
    }
}
