using FamilyRoots.UI.Database.Configurations.FamilyData;
using FamilyRoots.UI.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FamilyRoots.UI.Database.Configurations;

/// <summary>Configures introductory texts about families.</summary>
public sealed class FamilyHeaderConfiguration : IEntityTypeConfiguration<FamilyHeader>
{
    /// <summary>Configures the family header table and its initial data.</summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<FamilyHeader> builder)
    {
        builder.ToTable("FamilyHeader");
        builder.HasKey(text => text.Id);
        builder.Property(text => text.Author).IsRequired();
        builder.Property(text => text.Content).IsRequired();

        builder.HasOne(text => text.Family)
            .WithOne(family => family.Header)
            .HasForeignKey<FamilyHeader>(text => text.FamilyId);

        builder.HasData(Humbla.FamilyHeaders);
    }
}
