using FamilyRoots.UI.Database.Entities;

namespace FamilyRoots.UI.Features.FamilyTree.Models;

/// <summary>Represents a connection between two people on the family tree.</summary>
public sealed class FamilyTreeConnection
{
    /// <summary>Initializes a connection between two people.</summary>
    /// <param name="targetPersonId">The identifier of the other person in the relationship.</param>
    /// <param name="type">The role of the source person in relation to the target person.</param>
    public FamilyTreeConnection(int targetPersonId, RelationshipType type)
    {
        TargetPersonId = targetPersonId;
        Type = type;
    }

    /// <summary>Gets the identifier of the other person in the relationship.</summary>
    public int TargetPersonId { get; }

    /// <summary>Gets the role of the source person in relation to the target person.</summary>
    public RelationshipType Type { get; }
}
