namespace FamilyRoots.UI.Database.Entities;

/// <summary>Associates a person with a family.</summary>
public sealed class FamilyMember
{
    /// <summary>Gets or sets the family identifier.</summary>
    public int FamilyId { get; set; }

    /// <summary>Gets or sets the person identifier.</summary>
    public int PersonId { get; set; }
}
