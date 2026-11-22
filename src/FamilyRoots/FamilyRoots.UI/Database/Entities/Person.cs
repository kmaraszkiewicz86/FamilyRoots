namespace FamilyRoots.UI.Database.Entities;

/// <summary>Represents a person in the family history.</summary>
public sealed class Person
{
    /// <summary>Gets or sets the person's identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the person's given names, when known.</summary>
    public string? FirstName { get; set; }

    /// <summary>Gets or sets the person's surname, when known.</summary>
    public string? LastName { get; set; }

    /// <summary>Gets or sets the person's birth surname, when known.</summary>
    public string? BirthName { get; set; }

    /// <summary>Gets or sets the birth year, when known.</summary>
    public int? BirthYear { get; set; }

    /// <summary>Gets or sets the birth month, when known.</summary>
    public int? BirthMonth { get; set; }

    /// <summary>Gets or sets the birth day, when known.</summary>
    public int? BirthDay { get; set; }

    /// <summary>Gets or sets whether the birth date is given as circa because the exact date is not available in the source data.</summary>
    public bool BirthDateIsCirca { get; set; }

    /// <summary>Gets or sets the death year, when known.</summary>
    public int? DeathYear { get; set; }

    /// <summary>Gets or sets the death month, when known.</summary>
    public int? DeathMonth { get; set; }

    /// <summary>Gets or sets the death day, when known.</summary>
    public int? DeathDay { get; set; }

    /// <summary>Gets or sets whether the death date is given as circa because the exact date is not available in the source data.</summary>
    public bool DeathDateIsCirca { get; set; }

    /// <summary>Gets or sets source information that cannot be represented by the other properties.</summary>
    public string? SourceNotes { get; set; }

    /// <summary>Gets the families associated with this person.</summary>
    public IReadOnlyCollection<Family> Families { get; } = new List<Family>();

    /// <summary>Gets the relationships in which this person is the source.</summary>
    public IReadOnlyCollection<PersonRelationship> RelationshipsFrom { get; } = new List<PersonRelationship>();

    /// <summary>Gets the relationships in which this person is the target.</summary>
    public IReadOnlyCollection<PersonRelationship> RelationshipsTo { get; } = new List<PersonRelationship>();
}
