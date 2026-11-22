using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FamilyRoots.UI.Database;

/// <summary>Creates the context for EF Core design-time tools.</summary>
public sealed class FamilyRootsDbContextFactory : IDesignTimeDbContextFactory<FamilyRootsDbContext>
{
    /// <summary>Creates a context for design-time operations.</summary>
    /// <param name="args">The arguments supplied by EF Core tools.</param>
    /// <returns>A context configured for SQLite.</returns>
    public FamilyRootsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<FamilyRootsDbContext>()
            .UseSqlite("Data Source=familyroots.db")
            .Options;

        return new FamilyRootsDbContext(options);
    }
}
