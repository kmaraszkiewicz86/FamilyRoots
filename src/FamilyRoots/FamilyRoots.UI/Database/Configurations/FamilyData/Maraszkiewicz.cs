using FamilyRoots.UI.Database.Entities;

namespace FamilyRoots.UI.Database.Configurations.FamilyData;

internal static class Maraszkiewicz
{
    internal static readonly Person[] People =
    [
        new() { Id = 1, FirstName = "Eugeniusz", LastName = "Maraszkiewicz" },
        new() { Id = 2, FirstName = "Halina", LastName = "Maraszkiewicz", BirthName = "Gałęza" },
        new() { Id = 3, FirstName = "Andrzej", LastName = "Maraszkiewicz", BirthYear = 1961, BirthMonth = 6, BirthDay = 24 },
        new() { Id = 4, FirstName = "Tadeusz", LastName = "Maraszkiewicz", BirthYear = 1962, BirthMonth = 7, BirthDay = 12 },
        new() { Id = 5, FirstName = "Jolanta", LastName = "Chrzan", BirthYear = 1964, BirthMonth = 2, BirthDay = 20 },
        new() { Id = 6, FirstName = "Izabela", LastName = "Maraszkiewicz", BirthName = "Rosiak", BirthYear = 1961, BirthMonth = 10, BirthDay = 29 },
        new() { Id = 7, FirstName = "Krzysztof", LastName = "Maraszkiewicz" },
        new() { Id = 8, FirstName = "Emil", LastName = "Maraszkiewicz", BirthYear = 1985, BirthMonth = 7, BirthDay = 10 },
        new() { Id = 9, FirstName = "Joanna", LastName = "Maraszkiewicz" },
        new() { Id = 10, FirstName = "Stanisław", LastName = "Maraszkiewicz", BirthYear = 2022, BirthMonth = 2, BirthDay = 2 },
        new() { Id = 11, FirstName = "Weronika", LastName = "Maraszkiewicz", BirthYear = 2016, BirthMonth = 2, BirthDay = 18 },
        new() { Id = 12, FirstName = "Adam", LastName = "Maraszkiewicz" },
        new() { Id = 13, FirstName = "Bernard", LastName = "Maraszkiewicz" },
        new() { Id = 14, FirstName = "Agnieszka", LastName = "Maraszkiewicz" },
        new() { Id = 15, FirstName = "Emilia", LastName = "Maraszkiewicz" },
        new() { Id = 16, FirstName = "Katarzyna", LastName = "Maraszkiewicz" },
        new() { Id = 17, FirstName = "Joanna", LastName = "Maraszkiewicz", BirthName = "Kulczyńska", BirthYear = 1990, BirthMonth = 2, BirthDay = 25 },
        new() { Id = 18, FirstName = "Stefan", LastName = "Humbla", BirthYear = 1971, BirthMonth = 11, BirthDay = 7 }
    ];

    internal static readonly FamilyMember[] Members =
    [
        .. People.Select(person => new FamilyMember { FamilyId = 1, PersonId = person.Id })
    ];

    internal static readonly PersonRelationship[] Relationships =
    [
        new() { Id = 2, SourcePersonId = 1, TargetPersonId = 3, Type = RelationshipType.Parent },
        new() { Id = 3, SourcePersonId = 2, TargetPersonId = 3, Type = RelationshipType.Parent },
        new() { Id = 4, SourcePersonId = 1, TargetPersonId = 4, Type = RelationshipType.Parent },
        new() { Id = 5, SourcePersonId = 2, TargetPersonId = 4, Type = RelationshipType.Parent },
        new() { Id = 7, SourcePersonId = 4, TargetPersonId = 7, Type = RelationshipType.Parent },
        new() { Id = 8, SourcePersonId = 6, TargetPersonId = 7, Type = RelationshipType.Parent },
        new() { Id = 9, SourcePersonId = 4, TargetPersonId = 8, Type = RelationshipType.Parent },
        new() { Id = 10, SourcePersonId = 6, TargetPersonId = 8, Type = RelationshipType.Parent },
        new() { Id = 11, SourcePersonId = 8, TargetPersonId = 9, Type = RelationshipType.Spouse },
        new() { Id = 12, SourcePersonId = 8, TargetPersonId = 10, Type = RelationshipType.Parent },
        new() { Id = 13, SourcePersonId = 8, TargetPersonId = 11, Type = RelationshipType.Parent },
        new() { Id = 14, SourcePersonId = 3, TargetPersonId = 12, Type = RelationshipType.Parent },
        new() { Id = 15, SourcePersonId = 3, TargetPersonId = 13, Type = RelationshipType.Parent },
        new() { Id = 16, SourcePersonId = 5, TargetPersonId = 14, Type = RelationshipType.Parent },
        new() { Id = 17, SourcePersonId = 5, TargetPersonId = 15, Type = RelationshipType.Parent },
        new() { Id = 18, SourcePersonId = 5, TargetPersonId = 16, Type = RelationshipType.Parent },
        new() { Id = 19, SourcePersonId = 1, TargetPersonId = 5, Type = RelationshipType.Parent },
        new() { Id = 20, SourcePersonId = 2, TargetPersonId = 5, Type = RelationshipType.Parent },
        new() { Id = 21, SourcePersonId = 9, TargetPersonId = 10, Type = RelationshipType.Parent },
        new() { Id = 22, SourcePersonId = 7, TargetPersonId = 17, Type = RelationshipType.Spouse },
        new() { Id = 23, SourcePersonId = 4, TargetPersonId = 6, Type = RelationshipType.Spouse },
        new() { Id = 24, SourcePersonId = 18, TargetPersonId = 7, Type = RelationshipType.Stepparent },
        new() { Id = 39, SourcePersonId = 18, TargetPersonId = 8, Type = RelationshipType.Stepparent }
    ];
}
