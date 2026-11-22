namespace FamilyRoots.UI.Database.Entities;

/// <summary>Represents a relationship between two people.</summary>
public sealed class PersonRelationship
{
    /// <summary>Gets or sets the relationship identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the source person's identifier.</summary>
    public int SourcePersonId { get; set; }

    /// <summary>Gets or sets the source person.</summary>
    public Person SourcePerson { get; set; } = null!;

    /// <summary>Gets or sets the target person's identifier.</summary>
    public int TargetPersonId { get; set; }

    /// <summary>Gets or sets the target person.</summary>
    public Person TargetPerson { get; set; } = null!;

    /// <summary>Gets or sets the relationship from the source to the target person.</summary>
    public RelationshipType Type { get; set; }
}
