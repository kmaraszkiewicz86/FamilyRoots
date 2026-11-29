using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FamilyRoots.UI.Features.FamilyTree.Interfaces;
using FamilyRoots.UI.Features.FamilyTree.Models;

namespace FamilyRoots.UI.Features.FamilyTree.ViewModels;

/// <summary>Provides family tree data to the view.</summary>
public sealed class FamilyTreeViewModel : ObservableObject
{
    private readonly IFamilyTreeDataService dataService;
    private IReadOnlyCollection<FamilyTreePerson> people = [];

    /// <summary>Initializes the ViewModel with a family tree data service.</summary>
    /// <param name="dataService">The service that provides the family tree data.</param>
    public FamilyTreeViewModel(IFamilyTreeDataService dataService)
    {
        this.dataService = dataService;
        LoadTreeCommand = new AsyncRelayCommand(LoadTreeAsync);
    }

    /// <summary>Gets the people displayed on the family tree.</summary>
    public IReadOnlyCollection<FamilyTreePerson> People
    {
        get => people;
        private set => SetProperty(ref people, value);
    }

    /// <summary>Gets the command that loads the family tree data.</summary>
    public IAsyncRelayCommand LoadTreeCommand { get; }

    private async Task LoadTreeAsync()
    {
        People = await dataService.GetTreeAsync();
    }
}
