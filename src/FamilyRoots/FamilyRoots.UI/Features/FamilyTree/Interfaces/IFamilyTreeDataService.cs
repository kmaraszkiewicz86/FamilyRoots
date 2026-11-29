using FamilyRoots.UI.Features.FamilyTree.Models;

namespace FamilyRoots.UI.Features.FamilyTree.Interfaces;

/// <summary>Provides the people and connections displayed on the family tree.</summary>
public interface IFamilyTreeDataService
{
    /// <summary>Gets the people and connections that form the family tree.</summary>
    /// <param name="cancellationToken">The token used to cancel the operation.</param>
    /// <returns>The people in the tree and their connections.</returns>
    Task<IReadOnlyCollection<FamilyTreePerson>> GetTreeAsync(CancellationToken cancellationToken = default);
}
