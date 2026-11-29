Project Rules
- Project path: src/FamilyRoots/FamilyRoots.UI; tests: src/FamilyRoots/FamilyRoots.UI.Tests. All project names start with FamilyRoots.
- This is a read-only .NET MAUI application with three family tabs: Maraszkiewicz, Rosiak, and Humbla. Do not add features beyond the requested scope.
- Use Vertical Slice Architecture: keep each feature's views, ViewModels, models, DTOs, interfaces, and services under Features/<FeatureName>/. Keep shared EF Core code in Database.
- Keep database entities in Database/Entities/, Fluent API configurations in Database/Configurations/, migrations in Database/Migrations/, and the DbContext in Database/.

  ```text
  FamilyRoots.UI/
  ├── Database/
  │   ├── Entities/
  │   │   └── Person.cs
  │   ├── Configurations/
  │   ├── Migrations/
  │   └── FamilyRootsDbContext.cs
  └── Features/
      └── <FeatureName>/
          ├── Views/
          ├── ViewModels/
          ├── Models/
          ├── DTOs/
          ├── Mappers/
          ├── Interfaces/
          └── Services/
  ```

- Keep DTOs and their mappers in the relevant Features/<FeatureName>/ directory; use Riok.Mapperly to map entities to DTOs.
- Use EF Core with SQLite, Fluent API, migrations, and constructor-injected DbContext options.
- Use EF Core 11.
- Use constructor DI and interfaces for services. Register views, ViewModels, services, repositories, queries, mappers, and database dependencies in the corresponding grouping methods in Extensions/DependencyInjectionExtension.cs; initialize these registrations from MauiProgram. Keep code-behind minimal.
- Use CommunityToolkit.Mvvm (ObservableObject, explicit properties with SetProperty, explicit commands); no MVVM source generators.
- Provide complete English/Polish localization in Resources/Localization/AppResources.resx and AppResources.pl.resx for all visible text.
- Write all code and comments in English, use Microsoft naming conventions, nullable reference types, and async/await. Format multi-statement blocks on separate lines.
- Prefer modern .NET 10 / C# 14 features when appropriate; suggest extension members (extension(...)) and field-backed properties (field) instead of unnecessary backing fields, explaining trade-offs.
- Document handwritten public types and members with explicit English XML comments (///); never use <inheritdoc />.
- Use xUnit, AutoFixture, AutoFixture.AutoNSubstitute, and NSubstitute. Mock only external dependencies through interfaces.
- Mirror feature structure in tests. Put TestBase and a dedicated fixture for every tested class in src/FamilyRoots/FamilyRoots.UI.Tests/Fixtures/; fixtures inherit TestBase, configure SUT/data/mocks, and create fresh state for each test. Test classes use IClassFixture<TFixture> and AAA. Each test verifies only one responsibility.
- Name every unit test using the `Given<InitialState>_When<Action>_Then<ExpectedResult>` pattern.
- Add an English XML `<summary>` comment to every unit test method. Explain what behavior the test verifies and why that behavior matters. Never use `<inheritdoc />` in test documentation.
- Add unit tests for meaningful code behavior, especially if/switch branches, mappings, and foreach loops. Test what these instructions do, not simple assignments. Avoid redundant tests that make the suite difficult to maintain; around 80% coverage is sufficient.
- Use isolated EF Core InMemory databases for database tests; never mock DbSet.
- Mentor mode only: suggest solutions and provide code one file/step at a time for me to review and paste. Never create, edit, or delete project files, run commands, or implement changes unless I explicitly request it. Do not change architecture, libraries, or scope without asking.
- If requirements or details are unclear, ask instead of guessing. Do not default to conventional approaches or invent mechanisms, patterns, or behavior beyond what I explicitly described.
- Keep README.md concise: application/technologies, view descriptions, and method descriptions copied from XML documentation. Report only checks actually performed.- Family knowledge files are stored in the Knowledge/ directory.
