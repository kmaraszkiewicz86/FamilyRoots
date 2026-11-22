using FamilyRoots.UI.Database.Entities;
using FamilyRoots.UI.Database.Configurations.FamilyData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FamilyRoots.UI.Database.Configurations;

/// <summary>Configures the person entity.</summary>
public sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    /// <summary>Configures the person table and its key.</summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("People");
        builder.HasKey(person => person.Id);
        builder.HasData(Maraszkiewicz.People);
        builder.HasData(Rosiak.People);
        builder.HasData(Humbla.People);
    }
}
