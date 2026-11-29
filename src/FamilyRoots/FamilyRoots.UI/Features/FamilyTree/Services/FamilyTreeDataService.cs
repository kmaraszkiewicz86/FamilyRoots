using FamilyRoots.UI.Database.Entities;
using FamilyRoots.UI.Features.FamilyTree.Interfaces;
using FamilyRoots.UI.Features.FamilyTree.Models;

namespace FamilyRoots.UI.Features.FamilyTree.Services;

/// <summary>Provides an in-memory sample of the Maraszkiewicz family tree.</summary>
public sealed class FamilyTreeDataService : IFamilyTreeDataService
{
    private const int TadeuszId = 4;
    private const int IzabelaId = 6;
    private const int KrzysztofId = 7;
    private const int EmilId = 8;
    private const int JoannaId = 9;
    private const int StanislawId = 10;
    private const int WeronikaId = 11;
    private const int StefanId = 18;

    private static readonly IReadOnlyCollection<FamilyTreePerson> People =
    [
        new(TadeuszId, "Tadeusz Maraszkiewicz", 120, 60,
        [
            new(IzabelaId, RelationshipType.Spouse),
            new(KrzysztofId, RelationshipType.Parent),
            new(EmilId, RelationshipType.Parent)
        ]),
        new(IzabelaId, "Izabela Maraszkiewicz", 360, 60,
        [
            new(KrzysztofId, RelationshipType.Parent),
            new(EmilId, RelationshipType.Parent)
        ]),
        new(StefanId, "Stefan Humbla", 600, 60,
        [
            new(IzabelaId, RelationshipType.Spouse),
            new(KrzysztofId, RelationshipType.Stepparent),
            new(EmilId, RelationshipType.Stepparent)
        ]),
        new(KrzysztofId, "Krzysztof Maraszkiewicz", 120, 230, []),
        new(EmilId, "Emil Maraszkiewicz", 360, 230,
        [
            new(JoannaId, RelationshipType.Spouse),
            new(WeronikaId, RelationshipType.Parent),
            new(StanislawId, RelationshipType.Parent)
        ]),
        new(JoannaId, "Joanna Maraszkiewicz", 600, 230,
        [
            new(StanislawId, RelationshipType.Parent)
        ]),
        new(WeronikaId, "Weronika Maraszkiewicz", 300, 400, []),
        new(StanislawId, "Stanisław Maraszkiewicz", 540, 400, [])
    ];

    /// <summary>Gets the sample family tree with fixed card positions for the prototype view.</summary>
    /// <param name="cancellationToken">The token used to cancel the operation.</param>
    /// <returns>The sample people and their connections.</returns>
    public Task<IReadOnlyCollection<FamilyTreePerson>> GetTreeAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(People);
    }
}
