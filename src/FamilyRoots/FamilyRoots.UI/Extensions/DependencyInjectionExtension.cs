using FamilyRoots.UI.Database;
using FamilyRoots.UI.Features.FamilyTree.Interfaces;
using FamilyRoots.UI.Features.FamilyTree.Services;
using FamilyRoots.UI.Features.FamilyTree.ViewModels;
using FamilyRoots.UI.Features.FamilyTree.Views;
using Microsoft.EntityFrameworkCore;

namespace FamilyRoots.UI.Extensions;

/// <summary>Provides extension methods for registering application dependencies.</summary>
public static class DependencyInjectionExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the application dependencies.</summary>
        /// <returns>The service collection for further configuration.</returns>
        public IServiceCollection InitializeDependencyInjectionConfiguration()
        {
            return services
                .AddDatabase()
                .AddViews()
                .AddViewModels()
                .AddServices()
                .AddRepositories()
                .AddQueries()
                .AddMappers();
        }

        private IServiceCollection AddDatabase()
        {
            services.AddDbContext<FamilyRootsDbContext>(options =>
                options.UseSqlite($"Data Source={Path.Combine(FileSystem.AppDataDirectory, "familyroots.db")}"));

            return services;
        }

        private IServiceCollection AddViews()
        {
            services.AddTransient<FamilyTreePage>();

            return services;
        }

        private IServiceCollection AddViewModels()
        {
            services.AddTransient<FamilyTreeViewModel>();
            services.AddTransient<FamilySelectionViewModel>();

            return services;
        }

        private IServiceCollection AddServices()
        {
            return services.AddSingleton<IFamilyTreeDataService, FamilyTreeDataService>();
        }

        private IServiceCollection AddRepositories()
        {
            return services;
        }

        private IServiceCollection AddQueries()
        {
            return services;
        }

        private IServiceCollection AddMappers()
        {
            return services;
        }
    }
}
