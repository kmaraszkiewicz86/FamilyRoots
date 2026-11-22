namespace FamilyRoots.UI.Database.Entities;

/// <summary>Represents an introductory text about a family.</summary>
public sealed class FamilyHeader
{
    /// <summary>Gets or sets the text identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the identifier of the family described by the text.</summary>
    public int FamilyId { get; set; }

    /// <summary>Gets or sets the family described by the text.</summary>
    public Family Family { get; set; } = null!;

    /// <summary>Gets or sets the author's name.</summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>Gets or sets the text content.</summary>
    public string Content { get; set; } = string.Empty;
}
