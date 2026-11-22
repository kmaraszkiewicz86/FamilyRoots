using FamilyRoots.UI.Database.Entities;

namespace FamilyRoots.UI.Database.Configurations.FamilyData;

internal static class Rosiak
{
    internal static readonly Person[] People =
    [
        new() { Id = 19, FirstName = "Aleksander", LastName = "Rosiak", BirthYear = 1936, BirthMonth = 1, BirthDay = 2, DeathYear = 1996, DeathMonth = 10, DeathDay = 8 },
        new() { Id = 20, FirstName = "Jadwiga", LastName = "Rosiak", BirthName = "Stachyra", BirthYear = 1941, BirthMonth = 4, BirthDay = 15, DeathYear = 1992, DeathMonth = 5, DeathDay = 26 },
        new() { Id = 21, FirstName = "Bolesław", LastName = "Stachyra", BirthYear = 1906, BirthMonth = 11, BirthDay = 8, DeathYear = 1985, DeathMonth = 1, DeathDay = 27 },
        new() { Id = 22, FirstName = "Józefa", LastName = "Stachyra", BirthYear = 1912, BirthMonth = 11, BirthDay = 24, DeathYear = 1992, DeathMonth = 10, DeathDay = 16 },
        new() { Id = 23, FirstName = "Ludwig", LastName = "Stachyra", BirthName = "Stachyra", BirthYear = 1938, BirthMonth = 1, BirthDay = 1 },
        new() { Id = 24, FirstName = "Zofia", LastName = "Stachyra", BirthName = "Stachyra", BirthYear = 1945, BirthMonth = 2, BirthDay = 11, DeathYear = 2009, DeathMonth = 7, DeathDay = 1 },
        new() { Id = 25, FirstName = "Witold", LastName = "Stachyra", BirthName = "Stachyra" },
        new() { Id = 26, FirstName = "Irena", LastName = "Stachyra", BirthName = "Stachyra" }
    ];

    internal static readonly FamilyMember[] Members =
    [
        .. People.Select(person => new FamilyMember { FamilyId = 2, PersonId = person.Id }),
        new() { FamilyId = 2, PersonId = 6 },
        new() { FamilyId = 2, PersonId = 7 },
        new() { FamilyId = 2, PersonId = 8 },
        new() { FamilyId = 2, PersonId = 18 }
    ];

    internal static readonly PersonRelationship[] Relationships =
    [
        new() { Id = 25, SourcePersonId = 21, TargetPersonId = 20, Type = RelationshipType.Parent },
        new() { Id = 26, SourcePersonId = 22, TargetPersonId = 20, Type = RelationshipType.Parent },
        new() { Id = 27, SourcePersonId = 19, TargetPersonId = 6, Type = RelationshipType.Parent },
        new() { Id = 28, SourcePersonId = 20, TargetPersonId = 6, Type = RelationshipType.Parent },
        new() { Id = 29, SourcePersonId = 19, TargetPersonId = 20, Type = RelationshipType.Spouse },
        new() { Id = 30, SourcePersonId = 21, TargetPersonId = 23, Type = RelationshipType.Parent },
        new() { Id = 31, SourcePersonId = 22, TargetPersonId = 23, Type = RelationshipType.Parent },
        new() { Id = 32, SourcePersonId = 21, TargetPersonId = 24, Type = RelationshipType.Parent },
        new() { Id = 33, SourcePersonId = 22, TargetPersonId = 24, Type = RelationshipType.Parent },
        new() { Id = 34, SourcePersonId = 21, TargetPersonId = 25, Type = RelationshipType.Parent },
        new() { Id = 35, SourcePersonId = 22, TargetPersonId = 25, Type = RelationshipType.Parent },
        new() { Id = 36, SourcePersonId = 21, TargetPersonId = 26, Type = RelationshipType.Parent },
        new() { Id = 37, SourcePersonId = 22, TargetPersonId = 26, Type = RelationshipType.Parent },
        new() { Id = 38, SourcePersonId = 21, TargetPersonId = 22, Type = RelationshipType.Spouse }
    ];
}
