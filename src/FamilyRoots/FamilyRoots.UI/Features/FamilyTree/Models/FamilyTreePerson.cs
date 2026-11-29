namespace FamilyRoots.UI.Features.FamilyTree.Models;

/// <summary>Represents a person displayed as a card on the family tree.</summary>
public sealed class FamilyTreePerson
{
    /// <summary>Initializes a person at a fixed position in the family tree.</summary>
    /// <param name="id">The identifier used by connections between people.</param>
    /// <param name="displayName">The name displayed on the card.</param>
    /// <param name="x">The horizontal coordinate of the card's center in the tree.</param>
    /// <param name="y">The vertical coordinate of the card's center in the tree.</param>
    /// <param name="connections">The relationships originating from this person.</param>
    public FamilyTreePerson(int id, string displayName, float x, float y, IReadOnlyCollection<FamilyTreeConnection> connections)
    {
        Id = id;
        DisplayName = displayName;
        X = x;
        Y = y;
        Connections = Array.AsReadOnly(connections.ToArray());
    }

    /// <summary>Gets the identifier used by connections between people.</summary>
    public int Id { get; }

    /// <summary>Gets the name displayed on the card.</summary>
    public string DisplayName { get; }

    /// <summary>Gets the horizontal coordinate of the card's center in the tree.</summary>
    public float X { get; }

    /// <summary>Gets the vertical coordinate of the card's center in the tree.</summary>
    public float Y { get; }

    /// <summary>Gets the relationships originating from this person.</summary>
    public IReadOnlyCollection<FamilyTreeConnection> Connections { get; }
}
