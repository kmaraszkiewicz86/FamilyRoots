namespace FamilyRoots.UI.Database.Entities;

/// <summary>Represents a family and its members.</summary>
public sealed class Family
{
    /// <summary>Gets or sets the family identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the family name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets the people associated with the family.</summary>
    public IReadOnlyCollection<Person> People { get; } = new List<Person>();

    /// <summary>Gets or sets the optional introductory text for the family.</summary>
    public FamilyHeader? Header { get; set; }
}
