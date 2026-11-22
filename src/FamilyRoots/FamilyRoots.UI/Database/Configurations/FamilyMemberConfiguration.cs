using FamilyRoots.UI.Database.Configurations.FamilyData;
using FamilyRoots.UI.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FamilyRoots.UI.Database.Configurations;

/// <summary>Configures membership of people in families.</summary>
public sealed class FamilyMemberConfiguration : IEntityTypeConfiguration<FamilyMember>
{
    /// <summary>Configures the membership table and its initial data.</summary>
    /// <param name="builder">The builder used to configure the entity.</param>
    public void Configure(EntityTypeBuilder<FamilyMember> builder)
    {
        builder.ToTable("FamilyMembers");
        builder.HasKey(member => new { member.FamilyId, member.PersonId });

        builder.HasData(Maraszkiewicz.Members);
        builder.HasData(Rosiak.Members);
        builder.HasData(Humbla.Members);
    }
}
