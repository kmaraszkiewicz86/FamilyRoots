namespace FamilyRoots.UI.Database.Entities;

/// <summary>Describes the relationship from a source person to a target person.</summary>
public enum RelationshipType
{
    /// <summary>The source person is a parent of the target person.</summary>
    Parent = 1,

    /// <summary>The source person is a stepparent of the target person.</summary>
    Stepparent = 2,

    /// <summary>The source person is or was married to the target person.</summary>
    Spouse = 3
}
